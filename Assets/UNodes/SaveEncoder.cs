using System.Collections.Generic;
using System.Text;

namespace UNodes.Project
{
    public class SaveEncoder : BaseSaveEncoder
    {
        private const char KEY_VALUE_SEPARATOR = '¦';
        private const char PAIR_SEPARATOR = '‖';

        public override Dictionary<string, string> Decode(string saveDataString)
        {
            var result = new Dictionary<string, string>();

            if (string.IsNullOrEmpty(saveDataString))
                return result;

            var pairs = saveDataString.Split(PAIR_SEPARATOR);

            foreach (var pair in pairs)
            {
                int index = pair.IndexOf(KEY_VALUE_SEPARATOR);

                if (index < 0) continue;

                string key = pair.Substring(0, index);
                string value = pair.Substring(index + 1);

                result[key] = value;
            }

            return result;
        }

        public override string Encode(Dictionary<string, string> saveData)
        {
            var builder = new StringBuilder();

            foreach (var pair in saveData)
            {
                if (builder.Length > 0)
                    builder.Append(PAIR_SEPARATOR);

                builder.Append(pair.Key);
                builder.Append(KEY_VALUE_SEPARATOR);
                builder.Append(pair.Value);
            }

            return builder.ToString();
        }

    }
}
