using LinqExercise;

namespace ST10439397_PROG6212_ICE_Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Get the list of posts from the repository
            List<Post> posts = PostRepository.GetSamplePosts();

            // Use LINQ Count() extension method on the list
            int totalposts = posts.Count();
            int highestlikes = posts.Max(l => l.Likes);
            //var morningID = posts.Where(m => m.Content.Index()).ToList();
            var morningPost = posts.Where(m => m.Content.IndexOf("morning", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            double averageLikes = posts.Average(l => l.Likes);
            var topPost = posts.OrderByDescending(t => t.Likes).Take(3).ToList();

            Console.WriteLine("Total number of Posts: {0}", totalposts);
            Console.WriteLine("Highest number of Likes: {0}", highestlikes);
            Console.WriteLine("Average number of Likes: {0}", averageLikes);

            foreach (var post in morningPost)
            {
                Console.WriteLine("Posts containing morning: {0}", post.Content);
            }

            Console.WriteLine("\n");

            foreach (var top in topPost)
            {
                Console.WriteLine("Top Post: {0}", top.Content);
                Console.WriteLine("Top Post: {0}\n", top.Likes);
            }

        }
    }
}
public class Post
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int Likes { get; set; }

}