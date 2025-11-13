namespace Songs
{
    class Song
    {
        private string name;
        private string author;
        private Song prev;
        // Конструктор по умолчанию (для исправления ошибки)
        public Song()
        {
            name = "Unknown";
            author = "Unknown";
            prev = null;
        }
        // Конструктор с названием и автором (prev = null)
        public Song(string name, string author)
        {
            this.name = name;
            this.author = author;
            this.prev = null;
        }
        // Конструктор с названием, автором и предыдущей песней
        public Song(string name, string author, Song prevSong)
        {
            this.name = name;
            this.author = author;
            this.prev = prevSong;
        }
        public void SetName(string name)
        {
            this.name = name;
        }
        public void SetAuthor(string author)
        {
            this.author = author;
        }
        public void SetPrev(Song prevSong)
        {
            this.prev = prevSong;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Песня: '{name}', Исполнитель: {author}");
        }
        public string Title()
        {
            return $"'{name}' - {author}";
        }
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;
            Song otherSong = (Song)obj;
            return name == otherSong.name && author == otherSong.author;
        }
        public override int GetHashCode()
        {
            return (name + author).GetHashCode();
        }
    }
}
