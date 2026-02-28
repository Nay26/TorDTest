using Dalamud.Game;
using Dalamud.Game.Command;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

using FFNightClub.Config;
using FFNightClub.Windows;

using System;
using System.IO;
using System.Linq;
using Util;

namespace FFNightClub
{
    public sealed class FFNightClub : IDalamudPlugin
    {
        [PluginService] public static IClientState ClientState { get; private set; } = null!;
        [PluginService] public static IObjectTable Objects { get; private set; } = null!;

        [PluginService]
        internal static IGameInteropProvider GameInteropProvider { get; private set; } = null!;
        [PluginService] public static IPluginLog Log { get; private set; } = null!;
        [PluginService] public static ISigScanner SigScanner { get; private set; } = null!;
        [PluginService] public static IChatGui ChatGui { get; private set; } = null!;
        public static Chat Chat;

        public string Name => "FFNightClub";
        private const string CommandName = "/test";
        [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
        [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;

        private static MainWindow MainWindow;
        public WindowSystem WindowSystem = new("FFNightClub");

        public FFNightClub()
        {
            WindowSystem = new WindowSystem(Name);
            MainWindow = new MainWindow(this) { IsOpen = false };
            MainWindow.Config = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
            Chat = new Chat(SigScanner);
            MainWindow.Config.Initialize(PluginInterface);
            WindowSystem.AddWindow(MainWindow);
            MainWindow.Initialize();


            CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
            {
                HelpMessage = "A useful message to display in /xlhelp"
            });

            PluginInterface.UiBuilder.Draw += DrawUI;

            ChatGui.ChatMessage += (XivChatType type, int timestamp, ref SeString sender, ref SeString message, ref bool isHandled) =>
                MainWindow.TruthOrDareGame.OnChatMessage(type, (uint)timestamp, ref sender, ref message, ref isHandled);

            ChatGui.ChatMessage += (XivChatType type, int timestamp, ref SeString sender, ref SeString message, ref bool isHandled) =>
                MainWindow.GambaRPGGame.OnChatMessage(type, (uint)timestamp, ref sender, ref message, ref isHandled);
        }

        public void Dispose()
        {
            this.WindowSystem.RemoveAllWindows();
            CommandManager.RemoveHandler(CommandName);
        }

        private void OnCommand(string command, string args)
        {
            // in response to the slash command, just display our main ui
            MainWindow.IsOpen = true;
        }

        private void DrawUI()
        {
            this.WindowSystem.Draw();
        }
    }
}
