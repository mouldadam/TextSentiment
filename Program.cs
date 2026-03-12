using Azure;
using Azure.AI.TextAnalytics;

string key = "add key here";
string endpoint = "addd endpoint here";

AzureKeyCredential azureKeyCredential = new AzureKeyCredential(key);
Uri LanguageEndpoint = new(endpoint);

var client = new TextAnalyticsClient(LanguageEndpoint,azureKeyCredential);

var sentences = new List<string>
{
    "I loved the way you baked the cake. It tasted delicous. However it was too spicy. Next time you could add less spice",
    "the mobile app kept crashing every time i log in. Im extremely frustrated",
    "We need to schedule a meeting for the q3 finacial budgt"
};

// DocumentSentiment sentenceToAnalyse = client.AnalyzeSentiment(sentences);

AnalyzeSentimentResultCollection sentencesToAnalyse = client.AnalyzeSentimentBatch(sentences,
options : new AnalyzeSentimentOptions(){IncludeOpinionMining = true});

foreach( AnalyzeSentimentResult sentence in sentencesToAnalyse)
{
    Console.WriteLine($"Sentiment: {sentence.DocumentSentiment}");
    Console.WriteLine($"Positive score: {sentence.DocumentSentiment.ConfidenceScores.Positive:P}");
    Console.WriteLine($"Neutral score: {sentence.DocumentSentiment.ConfidenceScores.Neutral:P}");
    Console.WriteLine($"Negative score: {sentence.DocumentSentiment.ConfidenceScores.Negative:P}");
    
    foreach(var sentenceSentiment in sentence.DocumentSentiment.Sentences)
    {
        Console.WriteLine($"\tSentence Sentiment: {sentenceSentiment.Text}");
        Console.WriteLine($"\tSentence sentiment: {sentenceSentiment.Sentiment}");
        Console.WriteLine($"\tPositive score: {sentenceSentiment.ConfidenceScores.Positive:P}");
        Console.WriteLine($"\tNeutral score: {sentenceSentiment.ConfidenceScores.Neutral:P}");
        Console.WriteLine($"\tNegative score: {sentenceSentiment.ConfidenceScores.Negative:P}");
         foreach( var sentenceOpinion in sentenceSentiment.Opinions)
        {
            Console.WriteLine($"\t\tSentence Aspect: {sentenceOpinion.Target.Text}");
            Console.WriteLine($"\t\tSentiment: {sentenceOpinion.Target.Sentiment}");
            Console.WriteLine($"\t\tPositive: {sentenceOpinion.Target.ConfidenceScores.Positive}");
            Console.WriteLine($"\t\tNegative: {sentenceOpinion.Target.ConfidenceScores.Negative}");
            Console.WriteLine($"\t\tNeutral: {sentenceOpinion.Target.ConfidenceScores.Neutral}");
            foreach ( AssessmentSentiment assessment in sentenceOpinion.Assessments)
            {
                Console.WriteLine($"\t\t\tRelated Assessment: {assessment.Text}");
                Console.WriteLine($"\t\t\ttRelated Assessment sentiment: {assessment.Sentiment}");
                Console.WriteLine($"\t\t\tPositive score: {assessment.ConfidenceScores.Positive:0:00}");
                Console.WriteLine($"\t\t\tNegative score: {assessment.ConfidenceScores.Negative:0:00}");
                Console.WriteLine($"\t\t\tNeutral score: {assessment.ConfidenceScores.Neutral:0:00}");
            }
        }

       
    }
   Console.ReadKey();
}