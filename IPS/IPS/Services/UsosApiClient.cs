using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using HtmlAgilityPack;
using IPS.Models;
using IPS.Dtos;
using IPS.Data;

namespace IPS.Services;

[SuppressMessage("Usage", "CA1002")]
[SuppressMessage("Design", "CA1051")]
[SuppressMessage("Design", "CA1819")]
[SuppressMessage("Usage", "CA2234")]
[SuppressMessage("CodeQuality", "IDE0051")]

public class UsosApiClient
{
    private readonly HttpClient _http;
    public IReadOnlyList<Faculty> Faculties { get; private set; } = new List<Faculty>();
    public IReadOnlyList<CourseDto> Courses { get; private set; } = new List<CourseDto>();
    public IReadOnlyList<ProgrammeDto> Programmes { get; private set; } = new List<ProgrammeDto>();


    public UsosApiClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://apps.usos.pw.edu.pl/");
    }

    public async Task<List<string>> GetIds(string url, string field)
    {
        var ids = new List<string>();
        int num = 20;
        int start = 0;
        bool hasNext = true;

        while (hasNext)
        {
            try
            {
                Console.WriteLine($"Scraping start={start}");
                var curr = $"&num={num}&start={start}";

                var json = await _http.GetStringAsync(new Uri(url + curr));

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var items = root.GetProperty("items");

                foreach (var item in items.EnumerateArray())
                {
                    if (item.TryGetProperty(field, out var id))
                        ids.Add(id.GetString()!);
                }

                hasNext = root.GetProperty("next_page").GetBoolean();
                start += num;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        return ids;
    }

    public async Task<List<Faculty>> GetAllFacultiesAsync(List<string>? facultyIds, CancellationToken token)
    {
        if (facultyIds is null || facultyIds.Count == 0)
            return new List<Faculty>();

        var result = new List<Faculty>();

        foreach (var id in facultyIds)
        {
            token.ThrowIfCancellationRequested();
            try 
            {
                var faculty = await _http
                    .GetFromJsonAsync<Faculty>($"services/fac/faculty?fac_id={id}", token)
                    .ConfigureAwait(false);
                if (faculty is not null)
                {
                    result.Add(faculty);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[HTTP SKIPPED] {id}: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[JSON SKIPPED] {id}: {ex.Message}");
            }
            await Task.Delay(50, token);
        }

        return result;
    }


    public async Task<List<string>> ScrapeCourseIdsAsync(CancellationToken token)
    {
        var courseIds = new List<string>();
        using var usoswebClient = new HttpClient();
        int offset = 0;
        int limit = 500;
        bool hasMore = true;

        while (hasMore)
        {
            Console.WriteLine($"Scraping offset={offset}");

            token.ThrowIfCancellationRequested();
            var url = $"https://usosweb.usos.pw.edu.pl/kontroler.php?_action=katalog2/przedmioty/szukajPrzedmiotu&tab6c35_offset={offset}&tab6c35_limit={limit}&cp_showDescriptions=0&cp_showGroupsColumn=0&cp_cdydsDisplayLevel=2&f_tylkoWRejestracji=0&f_obcojezyczne=0&method=default&kierujNaPlanyGrupy=0&pattern=&prz_kod_pattern=&tab6c35_order=2a1a";
            var html = await usoswebClient.GetStringAsync(new Uri(url), token);
            await Task.Delay(150, token);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var nodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'_action=katalog2/przedmioty/pokazPrzedmiot&prz_kod=')]");

            foreach (var node in nodes)
            {
                var href = node.GetAttributeValue("href", "");
                var match = System.Text.RegularExpressions.Regex.Match(href, @"prz_kod=([\w\-]+)");
                if (match.Success)
                    courseIds.Add(match.Groups[1].Value);
            }

            hasMore = nodes != null && nodes.Count >= limit;
            offset += limit;
        }

        return courseIds.Distinct().ToList();
    }

    public async Task<List<string>> ScrapeProgramIdsAsync(CancellationToken token)
    {
        var codes = new List<string>();
        using var client = new HttpClient();
        
        int offset = 0;
        int limit = 500;
        bool hasMore = true;

        while (hasMore)
        {
            token.ThrowIfCancellationRequested();

            var url = $"https://usosweb.usos.pw.edu.pl/kontroler.php?_action=katalog2/programy/szukajProgramu&_pattern=&pattern=&tab_offset={offset}&tab_limit={limit}&tab_order=2a1a";
            var html = await client.GetStringAsync(url, token);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var nodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'_action=katalog2/programy/pokazProgram')]");
            if (nodes != null)
            {
                foreach (var node in nodes)
                {
                    var href = node.GetAttributeValue("href", "");
                    var match = System.Text.RegularExpressions.Regex.Match(href, @"prg_kod=([\w\-]+)");
                    if (match.Success)
                    {
                        codes.Add(match.Groups[1].Value);
                    }
                }
            }

            hasMore = nodes != null && nodes.Count >= limit;
            offset += limit;

            await Task.Delay(150, token);
        }

        return codes.Distinct().ToList();
    }



    public async Task<(List<CourseDto>, List<string>)> GetAllCoursesAsync(List<string>? courseIds, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(courseIds);

        var courses = new List<CourseDto>();
        var facultyIds = new HashSet<string>();
        
        foreach (var id in courseIds)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"course{id}");
        try
        {
            var dto = await _http.GetFromJsonAsync<CourseDto>(
                $"services/courses/course?course_id={id}&fields=id|name|is_currently_conducted|terms|fac_id|ects_credits_simplified", token
            );

            if (dto != null && dto.Active)
            {
                courses.Add(dto);
                facultyIds.Add(dto.FacultyId);
            }
        }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[HTTP SKIPPED] {id}: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[JSON SKIPPED] {id}: {ex.Message}");
            }
            await Task.Delay(50, token);
        }
        return (courses, facultyIds.ToList());
    }

    public async Task<(List<ProgrammeDto>, List<string>)> GetAllProgrammesAsync(List<string>? progIds, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(progIds);

        var programmes = new List<ProgrammeDto>();
        var facultyIds = new HashSet<string>();
        
        foreach (var id in progIds)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"programme{id}");
        try
        {
            var dto = await _http.GetFromJsonAsync<ProgrammeDto>(
                $"services/progs/programme?programme_id={id}&fields=id|name|all_faculties", token
            );

            if (dto != null && dto.Faculties.Count > 0)
            {
                programmes.Add(dto);
                facultyIds.Add(dto.Faculties.First().Id);
            }
        }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[HTTP SKIPPED] {id}: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[JSON SKIPPED] {id}: {ex.Message}");
            }
            await Task.Delay(50, token);
        }
        return (programmes, facultyIds.ToList());
    }

    public async Task GetAllData(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var courseIds = await ScrapeCourseIdsAsync(token);

        (Courses, var courseFacultyIds) = await GetAllCoursesAsync(courseIds, token);
        
        var programmeIds = await ScrapeProgramIdsAsync(token);
        Console.WriteLine(programmeIds.Count);
        (Programmes, var progFacultyIds) = await GetAllProgrammesAsync(programmeIds, token);
        var facultyIds = new HashSet<string>(courseFacultyIds);
        facultyIds.UnionWith(progFacultyIds);
        Faculties = await GetAllFacultiesAsync(facultyIds.ToList(), token);

    }

    public Task<List<string>> GetIds(Uri url, string field)
    {
        throw new NotImplementedException();
    }
}

