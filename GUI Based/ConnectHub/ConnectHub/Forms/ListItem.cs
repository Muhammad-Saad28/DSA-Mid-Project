namespace ConnectHub.Forms
{
    public class ListItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string AdditionalInfo { get; set; }

        public ListItem(string text, string value, string additionalInfo = "")
        {
            Text = text;
            Value = value;
            AdditionalInfo = additionalInfo;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}