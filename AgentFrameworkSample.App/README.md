# About

This project demonstrates the [Microsoft Agent Framework](https://github.com/microsoft/agent-framework), a modern framework designed for building, orchestrating, and deploying AI agents.

## Prerequisites

The following technologies are required to run this project:

- [.NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) - Required runtime
- [Ollama](https://ollama.com/) - Local LLM execution engine
- [Docker](https://www.docker.com/) (Optional) - Container runtime for Ollama

## Getting Started

### Select a Model

This example uses the `gemma3:1b` model, which is approximately 815MB in size. Consider model size when selecting alternatives, as larger models require more system resources.

>[!WARNING]
> Ollama will download and run AI models locally. Ensure sufficient disk space and system resources are available for your chosen model.

### Installation Options

#### Standard Installation

If Ollama is installed locally, run:

```bash
ollama pull gemma3:1b
```

#### Docker Installation

If you prefer to use Docker instead of installing Ollama directly, run:

```bash
docker run -d -v ollama_data:/root/.ollama -p 11434:11434 --name ollama ollama/ollama
```

Then pull the model:

```bash
docker exec -it ollama ollama pull gemma3:1b
```

### Run the Application

Once the model is downloaded, navigate to the project directory and start the application:

```bash
dotnet run
```

The interactive chat interface will launch. Send messages to communicate with the AI and wait for responses.

Press `Ctrl+C` to exit the application.