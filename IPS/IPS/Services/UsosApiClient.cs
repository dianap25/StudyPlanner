using System.Net.Http.Json;
using System.Text.Json;
using System.Linq;
using IPS.Models;
using HtmlAgilityPack;

namespace IPS.Services;

public class UsosApiClient
{
    private readonly HttpClient _http;
    private List<Faculty> faculties = new List<Faculty>();
    private List<Course> courses = new List<Course>();
    private List<Programme> programmes = new List<Programme>();
    private string letters = "qwertyuiopasdfghjklzxcvnmąćęłńóśźż";

    public UsosApiClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://apps.usos.pw.edu.pl/");
    }

    public async Task<List<string>> GetIds(string url, string field){
        var Ids = new List<string>();
        int num = 20;
        int start = 0;
        bool hasNext = true;

        while (hasNext)
            {
                try
                {
                    var curr = $"&num={num}&start={start}";

                    var json = await _http.GetStringAsync(url+curr);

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
        var facultyIds = new List<string>();
        foreach (var l in letters)
        {
            var url = $"services/fac/search?query={l}&lang=pl";
            facultyIds.AddRange(await GetIds(url, "id")); 
        }
        facultyIds = facultyIds.Distinct().ToList();
        return facultyIds;

    }

    public async Task<List<Faculty>> GetAllFacultiesAsync()
    {
        var facultyIds = await GetAllFacultyIdsAsync();
        var faculties = new List<Faculty>();

        foreach (var id in facultyIds)
        {
            var fac = await _http.GetFromJsonAsync<Faculty>($"services/fac/faculty?fac_id={id}");
            
            faculties.Add(fac);
        }
        return faculties;
    }

    // public async Task<List<string>> GetAllCourseIdsAsync(){
    //     var courseIds = new List<string>();
        
    //     foreach (var fac in faculties)
    //     {
    //         foreach (var l1 in letters)
    //             {
    //                 foreach (var l2 in letters)
    //                 {
    //                     var url = $"services/courses/search?lang=pl&name={l1}{l2}&fac_id={fac.Id}";
    //                     Console.WriteLine(url);
    //                     throw new Exception("STOP — debug message");

    //                     courseIds.AddRange(await GetIds(url, "course_id"));
    //                 }
    //             }
    //     }
    //     courseIds = courseIds.Distinct().ToList();
    //     return courseIds;
    // }


    public async Task<List<string>> ScrapeCourseIdsAsync()
    {
        var courseIds = new List<string>();
        var usoswebClient = new HttpClient();
        int offset = 0;
        int limit = 500;
        bool hasNext = true;
        int max = 19558; //temporary solution

        while (hasNext)
        {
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


    public async Task<List<Course>> GetAllCoursesAsync()
    {
        var courseIds = await ScrapeCourseIdsAsync();
        var courses = new List<Course>();

        foreach (var id in courseIds)
        {
            var c = await _http.GetFromJsonAsync<Course>($"services/courses/course?course_id={id}");
            courses.Add(c);
        }
        return courses;
    }

    public async Task GetAllData()
    {
        if (faculties.Count == 0)
            faculties = await GetAllFacultiesAsync();

        courses = await GetAllCoursesAsync();
        //programmes = await GetAllProgrammesAsync();
    }

}

