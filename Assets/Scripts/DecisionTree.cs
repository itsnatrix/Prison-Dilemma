using System;
using System.Collections.Generic;
using System.Linq; 

[Serializable]
public class SavedExample{
    public string contradicts; //Checks if the user contradicts themselves
    public string detail; //Checks to see how detailed the user is being 
    public string selfMentioned; //Checks if the user mentions themself
    public string confess; //Checks to see if the user confessed to the crime
    public string result; //The output that the AI determines, innocent or suspicious. Which is then used to determine if the user is guilty or not guilty

    public string Get(string n){
        switch(n){
        case "contradicts": return contradicts;
        case "detail" : return detail;
        case "selfMentioned": return selfMentioned;
        case "confess" : return confess;
        default: throw new ArgumentException("Unknown attribute: " + n);

        }
    }
}

//The list of examples the AI learns from wrapped in a class so JsonUtility can save and load it
[Serializable]
public class ExampleList{
    public List<SavedExample> examples = new List<SavedExample>();
}

//The base type for every piece of the tree; each piece can classify a situation
 public abstract class Node{
    public abstract string Classify(SavedExample situation);
}

//A leaf in the decision tree, the end point of the tree that holds the final answer
public class Leaf : Node{
    public string ai;
    public override string Classify(SavedExample s) => ai;
}

//Asks about one attribute and passes the situation to the child matching its value. Uses Default for a value it never saw in training
public class Split : Node{
    public string Attribute;
    public Dictionary<string, Node> Children = new Dictionary<string, Node>();
    public string Default;

    public override string Classify(SavedExample s){
        return Children.TryGetValue(s.Get(Attribute), out Node child)
            ? child.Classify(s)
            : Default;
    }
}

//Builds a decision tree from the training examples using the ID3 algorithm   
public static class ID3{
    static double Entropy(List<SavedExample> examples){
        return examples
            .GroupBy(e => e.result)
            .Sum(g => {
                double p = (double)g.Count() / examples.Count;
                return -p * Math.Log(p, 2);
            });
    }

    //How much asking about this attribute reduces entropy, higher = better question
    static double InfoGain(List<SavedExample> examples, string attribute){
        double after = examples
        .GroupBy(e => e.Get(attribute))
        .Sum(g => (double)g.Count() / examples.Count * Entropy(g.ToList()));
        return Entropy(examples) - after;
    }

    //Returns the most common result in a set of examples
    static string Majority(List<SavedExample> examples) =>
        examples.GroupBy(e => e.result)
        .OrderByDescending(g => g.Count())
        .First().Key;

    //Builds the tree: picks the attribute with the highest information gain, splits the examples by its values, then repeats for each group
    public static Node Build(List<SavedExample> examples, List<string> attributes){
        if (examples.Select(e => e.result).Distinct().Count() == 1)
            return new Leaf { ai = examples[0].result };

        if (attributes.Count == 0){
            return new Leaf { ai = Majority(examples) };
        }

        string best = attributes.OrderByDescending(a => InfoGain(examples, a)).First();

        var node = new Split { Attribute = best, Default = Majority(examples) };
        var remaining = attributes.Where(a => a != best).ToList();

        foreach (var group in examples.GroupBy(e => e.Get(best))){
            node.Children[group.Key] = Build(group.ToList(), remaining);
        }

        return node;
    }
}