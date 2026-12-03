namespace Backend
{
    public class Family
    {
        public List<string> Titles = new List<string> {"Grandfather", "Grandmother", "Father", "Mother", "Child 1", "Child2", "Child 3 (dog)"};
        public List<string> Names;
        public List<int> Ages;
        public Family(List<string> Ns, List<int> As)
        {
            this.Names = Ns;
            this.Ages = As;
        }
    }
}