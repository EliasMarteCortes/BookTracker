using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using BookTracker.Models;

namespace BookTracker.Pages
{
    public class SearchModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SearchModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public string? Query { get; set; }

        public List<OpenLibraryDoc> Results { get; set; } = new();
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(Query))
            {
                return;
            }

            var client = _httpClientFactory.CreateClient("OpenLibrary");
            var url = $"search.json?q={Uri.EscapeDataString(Query)}&limit=10" + 
                "&fields=key,title,author_name,cover_i,number_of_pages_median,first_publish_year";

            try
            {
                var result = await client.GetFromJsonAsync<OpenLibrarySearchResult>(url);
                Results = result?.Docs ?? new();
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Couldn't reach Open Library. Please try again.";
            }
        }
    }
}
