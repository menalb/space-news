using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using SmartComponents.LocalEmbeddings;
using SpaceNews.Scraper;
using SpaceNews.Shared.Database.Model;
using System.Globalization;
using MongoDB.Driver;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile($"appsettings.json")
    .Build();

var connectionString = config.GetConnectionString("SpaceNews");

//var apiKey = config.GetValue<string>("OpenAIKey");
// var youTubeAPIKey = config.GetValue<string>("YouTubeAPIKey") ?? throw new ArgumentNullException("YouTubeAPIKey");
//
// using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
// var logger = factory.CreateLogger<SpaceNewsProcessor>();
//
// using (var httpClient = new HttpClient())
// {
//     var videoReader = new YouTubeVideoReader(httpClient, youTubeAPIKey);
//     var feedReader = new FeedReader(httpClient);
//
//     var processor = new SpaceNewsProcessor(
//         connectionString ?? throw new ArgumentNullException(nameof(connectionString)),
//         feedReader,
//         videoReader,
//         logger
//         );
//     await processor.Process();
// }
//var client = new MongoDB.Driver.MongoClient(connectionString);
//var sk = Kernel.CreateBuilder().AddOpenAIChatCompletion("gpt-4o-mini", apiKey).Build();

//var summarizer = new SpaceNews.Summary.SummaryGenerator(sk, client);
//await summarizer.Generate();

//var conn = new MongoClient(connectionString);
//var database = conn.GetDatabase("SpaceNews");
//var videoSources = await database.GetSourcesCollection().Find(s => s.Type == "video").ToListAsync();


//// var channelId = "UCYNbYGl89UUowy8oXkipC-Q";
//var maxResult = 5;
//var publishedAfter =DateTime.UtcNow.AddDays(-10).ToString("yyyy-MM-dd'T'HH:mm:ss.fffK");

//using (var httpClient = new HttpClient())
//{
//    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
//    foreach (var s in videoSources)
//    {
//        var channelId = s.ChannelId;
//        var response = await httpClient.GetAsync($"https://www.googleapis.com/youtube/v3/search?key={apiKey}&part=id,snippet&channelId={channelId}&maxResults={maxResult}&order=date&type=video&publishedAfter={publishedAfter}");

//        response.EnsureSuccessStatusCode();

//        var result = System.Text.Json.JsonSerializer.Deserialize<Root>(await response.Content.ReadAsStringAsync());
//        using var embedder = new LocalEmbedder();

//        EmbeddingF32 GenerateEmbedding(Snippet snippet)
//        {
//            var s = $"### Title: {snippet.title} ### Description: {snippet.description}";
//            return embedder.Embed(s);
//        }

//        result.items.ForEach(item =>
//        {
//            Console.WriteLine("videoId: " + item.id.videoId);
//            Console.WriteLine("title: " + item.snippet.title);
//            Console.WriteLine("description " + item.snippet.description);
//            Console.WriteLine("publishedAt " + item.snippet.publishedAt);
//            Console.WriteLine("publishTime " + item.snippet.publishTime);
//            Console.WriteLine("thumbnails high " + item.snippet.thumbnails.high.url);
//            Console.WriteLine("thumbnails medium " + item.snippet.thumbnails.medium.url);

//            var entry = new NewsEntity
//            {
//                Title = item.snippet.title,
//                FeedItemId = item.id.videoId,
//                PublishDate = item.snippet.publishedAt,
//                Description = item.snippet.description,
//                SourceId = s.Id,
//                Source = s.Name,
//                Links = [
//                    new NewsLinkEntity{Title = "Thumbnails High", Uri= item.snippet.thumbnails.high.url ?? "" },
//                new NewsLinkEntity{Title = "Thumbnails Medium", Uri= item.snippet.thumbnails.medium.url ?? ""}
//                    ],
//                Embeddings = GenerateEmbedding(item.snippet).Values.ToArray(),
//            };
//        });
//    }
//}
//var recentlyUploadedVideos 

// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
public class Default
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class High
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class Id
{
    public string kind { get; set; }
    public string videoId { get; set; }
}

public class Item
{
    public string kind { get; set; }
    public string etag { get; set; }
    public Id id { get; set; }
    public Snippet snippet { get; set; }
}

public class Medium
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class PageInfo
{
    public int totalResults { get; set; }
    public int resultsPerPage { get; set; }
}

public class Root
{
    public string kind { get; set; }
    public string etag { get; set; }
    public string nextPageToken { get; set; }
    public string regionCode { get; set; }
    public PageInfo pageInfo { get; set; }
    public List<Item> items { get; set; }
}

public class Snippet
{
    public DateTime publishedAt { get; set; }
    public string channelId { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public Thumbnails thumbnails { get; set; }
    public string channelTitle { get; set; }
    public string liveBroadcastContent { get; set; }
    public DateTime publishTime { get; set; }
}

public class Thumbnails
{
    public Default @default { get; set; }
    public Medium medium { get; set; }
    public High high { get; set; }
}


