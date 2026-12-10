namespace UNodes
{
    public interface ISaveable
    {
        public string ToSaveString();
        public void ParseSaveString(string data);

    }
}
