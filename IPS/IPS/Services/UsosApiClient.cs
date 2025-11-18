using System.Net.Http.Json;
using System.Linq;
using IPS.Models;

namespace IPS.Services;

public class UsosApiClient
{
    private readonly HttpClient _http;

    public class FacultySearchResult
    {
        public string id { get; set; }
        public string match { get; set; }
    }

    public class FacSearchResponse
    {
        public List<FacultySearchResult> items { get; set; }
        public bool next_page { get; set; }
    }

    public UsosApiClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://apps.usos.pw.edu.pl/");
    }

    public async Task<List<string>> GetAllFacultyIdsAsync()
    {
        var facultyIds = new List<string>();
        int num = 20;
        int start = 0;
        bool hasNext = true;

        while (hasNext)
        {
            try
            {
                var url = $"services/fac/search?query=&lang=pl&num={num}&start={start}";
                Console.WriteLine(url);
                var response = await _http.GetFromJsonAsync<FacSearchResponse>(url);

                facultyIds.AddRange(response.items.Select(f => f.id));

                hasNext = response.next_page;
                Console.WriteLine(response.next_page);
                start += num;
            } 
            catch (HttpRequestException ex) when (ex.Message.Contains("500"))
            {
                if (num > 1)
                {
                    num--;
                    start--;
                }
                else
                {
                    throw;
                }
            }
        }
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

}

