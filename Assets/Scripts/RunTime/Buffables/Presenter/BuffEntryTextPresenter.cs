using TMPro;
using UnityEngine;

namespace Buffables
{
    public class BuffEntryTextPresenter : BuffEntryPresenter
    {
        [SerializeField] private TMP_Text text;
        public override void Present(FloatBuff floatBuff)
        {
            string symbol = string.Empty;
            switch (floatBuff.buffType)
            {
                case EFloatBuffType.Add:
                    symbol = "+";
                    break;
                case EFloatBuffType.Subtract:
                    symbol = "-";
                    break;
                case EFloatBuffType.Multiply:
                    symbol = "*";
                    break;
                case EFloatBuffType.Divide:
                    symbol = "/";
                    break;
            }

            string result = floatBuff.name + ": " + symbol + floatBuff.value.ToString();
            text.text = result;
        }
    }

}
