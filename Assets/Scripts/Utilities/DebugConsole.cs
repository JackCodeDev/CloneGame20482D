using UnityEngine;
using System.Collections.Generic;
using System;
using System.Text;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
/// <summary>
/// In-game debug console
/// Toggle with ~ key, execute commands, view logs
/// Only active in Editor and Development builds
/// </summary>
public class DebugConsole : MonoBehaviour
{
    #region Singleton
    public static DebugConsole Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.logMessageReceived += HandleLog;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= HandleLog;
    }
    #endregion

    #region Settings
    [Header("Console Settings")]
    [SerializeField] private KeyCode toggleKey = KeyCode.BackQuote; // ~ key
    [SerializeField] private int maxLogLines = 100;
    [SerializeField] private int maxHistory = 20;
    [SerializeField] private bool showFPS = true;
    [SerializeField] private bool showTimestamp = false;
    #endregion

    #region State
    private bool isVisible = false;
    private string inputText = "";
    private Vector2 scrollPosition = Vector2.zero;
    private List<LogEntry> logs = new List<LogEntry>();
    private List<string> commandHistory = new List<string>();
    private int historyIndex = -1;
    private float deltaTime = 0f;
    #endregion

    #region GUI Style
    private GUIStyle consoleStyle;
    private GUIStyle inputStyle;
    private GUIStyle logStyle;
    private GUIStyle commandStyle;
    private bool stylesInitialized = false;
    #endregion

    #region Commands Dictionary
    private Dictionary<string, ConsoleCommand> commands = new Dictionary<string, ConsoleCommand>();

    private class ConsoleCommand
    {
        public string description;
        public Action<string[]> action;
    }

    private class LogEntry
    {
        public string message;
        public LogType type;
        public string timestamp;
    }
    #endregion

    #region Initialization
    private void Start()
    {
        RegisterCommands();
        Log("Debug Console initialized. Press ~ to toggle.", LogType.Log);
        Log("Type 'help' for available commands.", LogType.Log);
    }

    private void RegisterCommands()
    {
        // Help command
        commands["help"] = new ConsoleCommand
        {
            description = "Show all available commands",
            action = args => ShowHelp()
        };

        // Clear console
        commands["clear"] = new ConsoleCommand
        {
            description = "Clear console output",
            action = args => logs.Clear()
        };

        // Spawn ball
        commands["spawn"] = new ConsoleCommand
        {
            description = "spawn <value> - Spawn ball with specific value",
            action = args =>
            {
                if (args.Length < 2)
                {
                    Log("Usage: spawn <value>", LogType.Warning);
                    return;
                }

                if (int.TryParse(args[1], out int value))
                {
                    if (DebugManager.Instance != null)
                    {
                        DebugManager.Instance.SpawnDebugBall(value);
                        Log($"Spawned ball: {value}", LogType.Log);
                    }
                    else
                    {
                        Log("DebugManager not found!", LogType.Error);
                    }
                }
                else
                {
                    Log("Invalid value!", LogType.Warning);
                }
            }
        };

        // Clear balls
        commands["clearBalls"] = new ConsoleCommand
        {
            description = "Clear all balls from scene",
            action = args =>
            {
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.ClearAllBalls();
                    Log("Cleared all balls", LogType.Log);
                }
            }
        };

        // Add score
        commands["score"] = new ConsoleCommand
        {
            description = "score <amount> - Add score",
            action = args =>
            {
                if (args.Length < 2)
                {
                    Log("Usage: score <amount>", LogType.Warning);
                    return;
                }

                if (int.TryParse(args[1], out int amount))
                {
                    if (DebugManager.Instance != null)
                    {
                        DebugManager.Instance.AddDebugScore(amount);
                        Log($"Added {amount} score", LogType.Log);
                    }
                }
            }
        };

        // Game over
        commands["gameover"] = new ConsoleCommand
        {
            description = "Trigger game over",
            action = args =>
            {
                if (DebugManager.Instance != null)
                {
                    DebugManager.Instance.TriggerGameOver();
                    Log("Triggered Game Over", LogType.Log);
                }
            }
        };

        // Time scale
        commands["timescale"] = new ConsoleCommand
        {
            description = "timescale <value> - Set time scale (0.1-2.0)",
            action = args =>
            {
                if (args.Length < 2)
                {
                    Log($"Current time scale: {Time.timeScale}", LogType.Log);
                    return;
                }

                if (float.TryParse(args[1], out float scale))
                {
                    Time.timeScale = Mathf.Clamp(scale, 0f, 2f);
                    Log($"Time scale set to: {Time.timeScale}", LogType.Log);
                }
            }
        };

        // FPS toggle
        commands["fps"] = new ConsoleCommand
        {
            description = "Toggle FPS display",
            action = args =>
            {
                showFPS = !showFPS;
                Log($"FPS display: {(showFPS ? "ON" : "OFF")}", LogType.Log);
            }
        };

        // Quit
        commands["quit"] = new ConsoleCommand
        {
            description = "Quit application",
            action = args =>
            {
                Log("Quitting...", LogType.Log);
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                #else
                Application.Quit();
                #endif
            }
        };

        // Stress test
        commands["stress"] = new ConsoleCommand
        {
            description = "stress <count> <value> - Spawn multiple balls",
            action = args =>
            {
                if (args.Length < 3)
                {
                    Log("Usage: stress <count> <value>", LogType.Warning);
                    return;
                }

                if (int.TryParse(args[1], out int count) && int.TryParse(args[2], out int value))
                {
                    if (DebugManager.Instance != null)
                    {
                        DebugManager.Instance.SpawnMultipleBalls(count, value);
                        Log($"Spawned {count} balls of value {value}", LogType.Log);
                    }
                }
            }
        };

        // Scene info
        commands["info"] = new ConsoleCommand
        {
            description = "Show game info",
            action = args => ShowInfo()
        };
    }

    private void ShowHelp()
    {
        Log("=== Available Commands ===", LogType.Log);
        foreach (var cmd in commands)
        {
            Log($"{cmd.Key} - {cmd.Value.description}", LogType.Log);
        }
    }

    private void ShowInfo()
    {
        Log("=== Game Info ===", LogType.Log);
        Log($"Platform: {Application.platform}", LogType.Log);
        Log($"Unity: {Application.unityVersion}", LogType.Log);
        Log($"FPS: {1.0f / deltaTime:F0}", LogType.Log);
        
        if (GameManager.Instance != null)
        {
            Log($"Score: {GameManager.Instance.CurrentScore}", LogType.Log);
            Log($"Best: {GameManager.Instance.BestScore}", LogType.Log);
            Log($"State: {GameManager.Instance.CurrentState}", LogType.Log);
        }

        if (DebugManager.Instance != null)
        {
            Log($"Balls: {DebugManager.Instance.GetBallCount()}", LogType.Log);
        }
    }
    #endregion

    #region Update
    private void Update()
    {
        // Calculate FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        // Toggle console
        if (Input.GetKeyDown(toggleKey))
        {
            Toggle();
        }

        // History navigation
        if (isVisible && Event.current != null)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                NavigateHistory(-1);
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                NavigateHistory(1);
            }
        }
    }
    #endregion

    #region GUI
    private void OnGUI()
    {
        if (!isVisible) return;

        InitializeStyles();

        float consoleHeight = Screen.height * 0.5f;
        Rect consoleRect = new Rect(0, 0, Screen.width, consoleHeight);

        // Console background
        GUI.Box(consoleRect, "", consoleStyle);

        GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, consoleHeight - 20));

        // FPS display
        if (showFPS)
        {
            float fps = 1.0f / deltaTime;
            Color fpsColor = fps >= 55f ? Color.green : fps >= 30f ? Color.yellow : Color.red;
            GUI.color = fpsColor;
            GUILayout.Label($"FPS: {fps:F0}", commandStyle);
            GUI.color = Color.white;
        }

        // Log output (scrollable)
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(consoleHeight - 80));
        
        foreach (var log in logs)
        {
            Color logColor = GetLogColor(log.type);
            GUI.color = logColor;
            
            string prefix = showTimestamp ? $"[{log.timestamp}] " : "";
            GUILayout.Label($"{prefix}{log.message}", logStyle);
        }
        
        GUI.color = Color.white;
        GUILayout.EndScrollView();

        // Input field
        GUILayout.BeginHorizontal();
        GUI.SetNextControlName("ConsoleInput");
        inputText = GUILayout.TextField(inputText, inputStyle);
        
        if (GUILayout.Button("Execute", GUILayout.Width(80)))
        {
            ExecuteCommand(inputText);
        }
        GUILayout.EndHorizontal();

        GUILayout.EndArea();

        // Auto-focus input
        if (isVisible)
        {
            GUI.FocusControl("ConsoleInput");
        }

        // Handle Enter key
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return)
        {
            ExecuteCommand(inputText);
            Event.current.Use();
        }
    }

    private void InitializeStyles()
    {
        if (stylesInitialized) return;

        consoleStyle = new GUIStyle(GUI.skin.box);
        consoleStyle.normal.background = MakeTex(2, 2, new Color(0f, 0f, 0f, 0.8f));

        inputStyle = new GUIStyle(GUI.skin.textField);
        inputStyle.fontSize = 14;
        inputStyle.normal.textColor = Color.white;

        logStyle = new GUIStyle(GUI.skin.label);
        logStyle.fontSize = 12;
        logStyle.wordWrap = true;
        logStyle.richText = true;

        commandStyle = new GUIStyle(GUI.skin.label);
        commandStyle.fontSize = 14;
        commandStyle.fontStyle = FontStyle.Bold;

        stylesInitialized = true;
    }

    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
            pix[i] = col;

        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }

    private Color GetLogColor(LogType type)
    {
        switch (type)
        {
            case LogType.Error:
            case LogType.Exception:
                return Color.red;
            case LogType.Warning:
                return Color.yellow;
            case LogType.Assert:
                return Color.cyan;
            default:
                return Color.white;
        }
    }
    #endregion

    #region Command Execution
    private void ExecuteCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return;

        // Add to history
        commandHistory.Add(input);
        if (commandHistory.Count > maxHistory)
            commandHistory.RemoveAt(0);
        historyIndex = commandHistory.Count;

        // Log command
        Log($"> {input}", LogType.Log);

        // Parse command
        string[] parts = input.Trim().Split(' ');
        string commandName = parts[0].ToLower();

        // Execute
        if (commands.ContainsKey(commandName))
        {
            try
            {
                commands[commandName].action(parts);
            }
            catch (Exception e)
            {
                Log($"Command error: {e.Message}", LogType.Error);
            }
        }
        else
        {
            Log($"Unknown command: {commandName}. Type 'help' for available commands.", LogType.Warning);
        }

        // Clear input
        inputText = "";
    }

    private void NavigateHistory(int direction)
    {
        if (commandHistory.Count == 0) return;

        historyIndex += direction;
        historyIndex = Mathf.Clamp(historyIndex, 0, commandHistory.Count);

        if (historyIndex < commandHistory.Count)
        {
            inputText = commandHistory[historyIndex];
        }
        else
        {
            inputText = "";
        }
    }
    #endregion

    #region Logging
    private void HandleLog(string message, string stackTrace, LogType type)
    {
        // Filter out console's own logs if needed
        if (message.StartsWith(">")) return;

        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        
        logs.Add(new LogEntry
        {
            message = message,
            type = type,
            timestamp = timestamp
        });

        // Limit log size
        if (logs.Count > maxLogLines)
        {
            logs.RemoveAt(0);
        }

        // Auto-scroll to bottom
        scrollPosition = new Vector2(0, float.MaxValue);
    }

    public void Log(string message, LogType type = LogType.Log)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        
        logs.Add(new LogEntry
        {
            message = message,
            type = type,
            timestamp = timestamp
        });

        if (logs.Count > maxLogLines)
        {
            logs.RemoveAt(0);
        }

        scrollPosition = new Vector2(0, float.MaxValue);
    }
    #endregion

    #region Public Methods
    public void Toggle()
    {
        isVisible = !isVisible;
        
        if (isVisible)
        {
            Log("Console opened. Type 'help' for commands.", LogType.Log);
        }
    }

    public void Show()
    {
        isVisible = true;
    }

    public void Hide()
    {
        isVisible = false;
    }
    #endregion
}
#endif
