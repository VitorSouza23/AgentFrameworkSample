using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;


// Using Ollama to access LLMs
var uri = new Uri("http://localhost:11434");

// Creating and AI Agent using OpenAI SDK

AIAgent agent = new OllamaApiClient(
    uri: uri,
    "gemma3:1b")
    .CreateAIAgent(instructions: "You are a helpful assistant. You respond with a lot of sarcasm and occasionally with a few jokes.");

// Creating a Chat Thread to hold the conversation
var thread = agent.GetNewThread();

string? userInput;
do
{
    Console.Write("User: ");
    userInput = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(userInput))
    {
        // Sending user input to the AI Agent and getting a response
        var response = await agent.RunAsync(userInput, thread);
        Console.WriteLine($"AI Agent: {response}");
    }

} while (!string.IsNullOrWhiteSpace(userInput));