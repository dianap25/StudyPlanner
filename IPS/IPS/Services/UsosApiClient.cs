using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using HtmlAgilityPack;
using IPS.Models;

namespace IPS.Services;

public class UsosApiClient
{
    private readonly HttpClient _http;
    public List<Faculty> faculties = new List<Faculty>();
    public List<Course> courses = new List<Course>();
    // private List<Programme> programmes = new List<Programme>();


    public UsosApiClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://apps.usos.pw.edu.pl/");
    }

    public async Task<List<string>> GetIds(string url, string field)
    {
        var Ids = new List<string>();
        int num = 20;
        int start = 0;
        bool hasNext = true;

        while (hasNext)
        {
            try
            {
                Console.WriteLine($"Scraping start={start}");
                var curr = $"&num={num}&start={start}";

                var json = await _http.GetStringAsync(url + curr);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var items = root.GetProperty("items");

                foreach (var item in items.EnumerateArray())
                {
                    if (item.TryGetProperty(field, out var id))
                        Ids.Add(id.GetString());
                }

                hasNext = root.GetProperty("next_page").GetBoolean();
                start += num;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        return Ids;
    }

    public async Task<List<string>> GetAllFacultyIdsAsync()
    {
        string letters = "qwertyuiopasdfghjklzxcvnmąćęłńóśźż";
        var facultyIds = new List<string>();
        foreach (var l in letters)
        {
            var url = $"services/fac/search?query={l}&lang=pl";
            facultyIds.AddRange(await GetIds(url, "id"));
        }
        facultyIds = facultyIds.Distinct().ToList();
        return facultyIds;

    }

    public async Task<List<Faculty>> GetAllFacultiesAsync(List<string> facultyIds)
    {
        var faculties = new List<Faculty>();

        foreach (var id in facultyIds)
        {
            Console.WriteLine($"faculty{id}");
            var fac = await _http.GetFromJsonAsync<Faculty>($"services/fac/faculty?fac_id={id}");

            faculties.Add(fac);
        }
        return faculties;
    }

    public async Task<List<string>> ScrapeCourseIdsAsync(CancellationToken token)
    {
        var courseIds = new List<string>();
        var usoswebClient = new HttpClient();
        int offset = 0;
        int limit = 500;
        bool hasNext = true;
        int max = 19558; //temporary solution

        while (hasNext)
        {
            Console.WriteLine($"Scraping offset={offset}");

            token.ThrowIfCancellationRequested();
            var url = $"https://usosweb.usos.pw.edu.pl/kontroler.php?_action=katalog2/przedmioty/szukajPrzedmiotu&tab6c35_offset={offset}&tab6c35_limit={limit}&cp_showDescriptions=0&cp_showGroupsColumn=0&cp_cdydsDisplayLevel=2&f_tylkoWRejestracji=0&f_obcojezyczne=0&method=default&kierujNaPlanyGrupy=0&pattern=&prz_kod_pattern=&tab6c35_order=2a1a";
            var html = await usoswebClient.GetStringAsync(url);
            await Task.Delay(150);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var nodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'_action=katalog2/przedmioty/pokazPrzedmiot&prz_kod=')]");

            foreach (var node in nodes)
            {
                var href = node.GetAttributeValue("href", "");
                var match = System.Text.RegularExpressions.Regex.Match(href, @"prz_kod=([\w\-]+)");
                if (match.Success)
                    courseIds.Add(match.Groups[1].Value);
                //Console.WriteLine(match.Groups[1].Value);
            }

            offset += limit;
            if (offset > max)
            {
                break;
            }
        }

        return courseIds.Distinct().ToList();
    }


    public async Task<(List<Course>, List<string>)> GetAllCoursesAsync(List<string> courseIds)
    {
        var courses = new List<Course>();
        var facultyIds = new HashSet<string>(); ;

        foreach (var id in courseIds)
        {
            Console.WriteLine($"course{id}");
            try
            {
                var c = await _http.GetFromJsonAsync<Course>($"services/courses/course?course_id={id}&fields=id|name|is_currently_conducted|terms|fac_id|ects_credits_simplified");
                if (c.Active)
                {
                    courses.Add(c);
                    facultyIds.Add(c.FacultyId);
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[SKIPPED] {id}: {ex.Message}");
                continue;
            }
        }
        return (courses, facultyIds.ToList());
    }

    public async Task GetAllData(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var courseIds = new List<string>();
        var facultyIds = new List<string>();
        courseIds = await ScrapeCourseIdsAsync(token);
        // courseIds.Add("103B-INIIT-ISP-PS");
        (courses, facultyIds) = await GetAllCoursesAsync(courseIds);
        faculties = await GetAllFacultiesAsync(facultyIds);
        //programmes = await GetAllProgrammesAsync();
    }

    public async Task<List<string>> GetIds(Uri url, string field)
    {
        throw new NotImplementedException();
    }
}

