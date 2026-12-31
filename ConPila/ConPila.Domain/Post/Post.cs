using ConPila.Domain.Auth;

namespace ConPila.Domain.Post
{
    public class Post
    {
        private long id;

        public long Id { get => id; set => id = value; }

        private string body = string.Empty;

        public string Body { get => body; set => body = value; }

        private ConPila.Domain.FileSystem.File? file;

        public virtual ConPila.Domain.FileSystem.File? File { get => file; set => file = value; }

        private User? user;
        
        public virtual User? User { get => user; set => user = value; }
    }
}