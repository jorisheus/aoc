using System.Drawing;
using System.Text.RegularExpressions;

public class HelperDay13 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var compares = new List<Tuple<ArrayElement, ArrayElement>>();
        var packets = new List<ArrayElement>();
        var score = 0;
        for (var i = 0; i < lines.Length; i += 3)
        {
            compares.Add(new Tuple<ArrayElement, ArrayElement>(
                Element.FromString(lines[i]).Item1 as ArrayElement,
                Element.FromString(lines[i + 1]).Item1 as ArrayElement));
            
            
        }

        for (var i = 0; i < compares.Count; i++)
        {
            if ((compares[i].Item1.LessThan(compares[i].Item2) ?? true) == true)
                score += (i + 1);
            packets.Add(compares[i].Item1);
            packets.Add(compares[i].Item2);
        }

        var divider1 = Element.FromString("[[2]]").Item1 as ArrayElement;
        var divider2 = Element.FromString("[[6]]").Item1 as ArrayElement;
        packets.Add(divider1);
        packets.Add(divider2);
        
        //Ok this is a really dumb sorting algorythm.
        packets.Sort((e1, e2) =>
        {
            var value = e1.LessThan(e2);
            if (value == null) return 0;
            if (value == true) return -1;
            return 1;
        });

        var score2 = (packets.IndexOf(divider1) + 1) * (packets.IndexOf(divider2) + 1);
        

        return score + Environment.NewLine + score2;
    }

    public abstract record Element
    {

        public abstract bool? LessThan(Element el);

        public static Tuple<Element, int> FromString(string input)
        {
            //[1,[2,[3,[4,[5,6,7]]]],8,9]
            //[1,[2,[6],3]]
            var numberElementMatch = new Regex(@"^\d+");
            
            var nem = numberElementMatch.Match(input);
            if (nem.Success)
            {
                return new Tuple<Element, int>(new NumberElement(int.Parse(nem.Value)), nem.Length);
            }


            if (input[0] != '[')
                throw new Exception("I dont understand");
            
            var i = 1;
            var contents = new List<Element>();
            while (i < input.Length)
            {
                if (input[i] == ']')
                    return new Tuple<Element, int>(new ArrayElement(contents.ToArray()), i + 1);

                if (input[i] == ',')
                    i++;
                
                var next = FromString(input.Substring(i));
                contents.Add(next.Item1);
                i += next.Item2;
            }

            return new Tuple<Element, int>(new ArrayElement(Array.Empty<Element>()), 0);
        }
    }

    public record NumberElement(int Value) : Element
    {
        public override bool? LessThan(Element el) => el switch
        {
            NumberElement ne => Value < ne.Value ? true : Value == ne.Value ? null : false,
            ArrayElement ae => new ArrayElement(new Element[] {new NumberElement(Value)}).LessThan(ae),
            _ => throw new NotImplementedException()
        };
    }
    
    public  record ArrayElement(Element[] Value) : Element
    {
        public override bool? LessThan(Element el) => el switch
        {
            NumberElement ne => LessThan(new ArrayElement(new Element[] {new NumberElement(ne.Value)})),
            ArrayElement ae => CompareArray(ae),
            _ => throw new NotImplementedException()
        };

        private bool? CompareArray(ArrayElement ae)
        {
            for (int i = 0; i < Value.Length; i++)
            {
                if (ae.Value.Length == i)
                    return false;

                var isLessThan = Value[i].LessThan(ae.Value[i]);
                if (isLessThan == true) return true;
                if (isLessThan == false) return false;
            }

            if (Value.Length < ae.Value.Length)
                return true;

            return null;
        }
    }
}