using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using static MusicBeePlugin.Plugin;

namespace MusicBeePlugin
{
    /// <summary>WaveSurfer-style waveform options. One instance for Average and one for Peaks (kept separate).</summary>


    internal sealed class GradientTheaterSettings
    {
        public bool LoggingEnabled = true;
        public bool ShowPlayerControls = true;
        public bool ShowVolumeSlider = true;
        public int[] PlayerControlButtonSizes = Enumerable.Repeat(34, 23).ToArray();
        public int[] PlayerControlCornerPercents = { 100, 100, 100, 100, 100, 100, 100, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] PlayerControlSquareCornerRadii = new int[23];
        public int[] PlayerControlIconPercents = Enumerable.Repeat(42, 23).ToArray();
        public int[] PlayerControlIconOffsetX = new int[23];
        public int[] PlayerControlIconOffsetY = new int[23];
        public int PlayerControlSpacing = 10;
        public int PlayerControlVolumeWidth = 140;
        public int PlayerControlsHorizontalOffset;
        public int PlayerControlsVerticalOffset;
        public int PlayerBarButtonStyle;          // 0 = flat (original), 1 = neumorphic, 2 = icons only
        public int PlayerBarNeumorphDistance = 6; // shadow distance in px
        // button face colour while a toggle button is on: 0 Equaliser, 1 Last.fm, 2 Shuffle, 3 Auto-DJ, 4 Repeat all, 5 Repeat one
        public int[] PlayerControlOnColors =
        {
            Color.FromArgb(150, 186, 232).ToArgb(), Color.FromArgb(236, 152, 146).ToArgb(),
            Color.FromArgb(160, 214, 172).ToArgb(), Color.FromArgb(240, 200, 128).ToArgb(),
            Color.FromArgb(150, 186, 232).ToArgb(), Color.FromArgb(196, 170, 226).ToArgb()
        };
        public bool[] PlayerControlIconColorEnabled = new bool[23];
        public int[] PlayerControlIconColors = Enumerable.Repeat(Color.FromArgb(70, 70, 70).ToArgb(), 23).ToArray();
        public int[] PlayerControlFaceColors = new int[23];   // normal button face colour per button, 0 = automatic (default look)
        public int PlayerBarIconRoundness;        // 0 = sharp icons (original), 100 = fully rounded (Apple Music style)
        public int PlayerBarNeumorphStrength = 60; // shadow strength in %
        // Element ids: 0-10 buttons (9 = retired mini player), 11 volume, 12 rating, 13 progress bar (seek bar with times),
        // 14-23 = the ten custom buttons. Per-button arrays (size, corner, icon...) use setting index 13 + custom number.
        public int[] PlayerControlElementSpacing = Enumerable.Repeat(10, 26).Concat(Enumerable.Repeat(0, 10)).ToArray();
        public int[] PlayerControlElementOrder = Enumerable.Range(0, 36).ToArray();
        public string[] PlayerControlCustomIcons = Enumerable.Repeat(string.Empty, 24).ToArray();
        public string[] PlayerControlStateCustomIcons = new string[72];
        public bool[] PlayerControlButtonVisible =
            { true, true, true, true, true, false, false, false, false, false, false, false, false, false,
              false, false, false, false, false, false, false, false, false, false };
        public int[] PlayerControlElementSides = { 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        // Custom buttons: action 0 = none, 1 = keyboard shortcut, 2 = MusicBee command
        public bool[] CustomButtonExists = new bool[10];
        public int[] CustomButtonActionTypes = new int[10];
        public string[] CustomButtonActionValues = Enumerable.Repeat(string.Empty, 10).ToArray();
        public string[] CustomButtonNames = Enumerable.Repeat(string.Empty, 10).ToArray();
        // Progress bar: track tags above the bar (one object with the bar)
        public bool ProgressBarShowTags;
        public int ProgressBarTagPreset;      // 0 = same as Track info display, 1 = Artist - Title, 2 = Title, 3 = Artist, 4 = Album, 5 = Artist - Album - Title
        public int ProgressBarTagFontSize = 12;
        public int ProgressBarTagGap = 4;
        public int ProgressBarTagColorArgb = Color.FromArgb(65, 65, 65).ToArgb();
        public int TrackInfoTag = (int)Plugin.MetaDataType.TrackTitle;
        public string TrackInfoTags = string.Empty;
        public int ArtworkPopupSize = 800;    // longest side of the large album art pop-up, px
        public int ArtworkPopupOffsetX;       // from the centre of the screen, px
        public int ArtworkPopupOffsetY;
        public int ArtworkPopupCorner;        // corner radius, px
        public int ArtworkPopupStyle;         // 0 = flat, 1 = neumorphic, 2 = neumorphic with inside shadow
        public int ArtworkPopupNeumorphDistance = 12;
        public int ArtworkPopupInsideWidth = 24;      // width of the inside shadow ("w/ inside" style), px
        public int ArtworkPopupInsideStrength = 70;   // darkness of the inside shadow, %
        public int ArtworkPopupBorderWidth = 10;
        public int ArtworkPopupBorderTopArgb = Color.FromArgb(255, 240, 240, 240).ToArgb();
        public int ArtworkPopupBorderBottomArgb = Color.FromArgb(255, 212, 212, 212).ToArgb();
        public bool ArtworkPopupBorderMiddleEnabled;
        public int ArtworkPopupBorderMiddleArgb = Color.FromArgb(255, 226, 226, 226).ToArgb();
        public bool ProgressBarNeumorphic;
        // mini display (the frame around the progress bar): its own copy of the main display settings
        public int MiniDisplayCornerRadius = 20;
        public int MiniDisplayBorderStyle = 0;
        public int MiniDisplayBorderWidth = 6;
        public int MiniDisplayNeumorphDistance = 6;
        public int MiniDisplayBorderTopArgb = Color.FromArgb(150, 145, 145, 145).ToArgb();
        public int MiniDisplayBorderBottomArgb = Color.FromArgb(150, 145, 145, 145).ToArgb();
        public int MiniDisplayBorderMiddleArgb = Color.FromArgb(150, 145, 145, 145).ToArgb();
        public int MiniDisplayFillTopArgb = Color.FromArgb(224, 224, 224).ToArgb();
        public int MiniDisplayFillBottomArgb = Color.FromArgb(204, 204, 204).ToArgb();
        public int MiniDisplayFillMiddleArgb = Color.FromArgb(214, 214, 214).ToArgb();
        public bool MiniDisplayShowBorder = true;
        public bool MiniDisplayBorderMiddleEnabled;
        public bool MiniDisplayFillEnabled;
        public bool MiniDisplayFillMiddleEnabled;

        public bool ProgressBarTimesAbove;         // elapsed / total time above the bar (left and right ends) instead of beside it
        public int ProgressBarTimeGap = 4;         // space between the times and the bar, px (beside: horizontal, above: vertical)
        public bool ProgressBarMiniDisplay;        // frame the progress bar (tags, bar, times) like the main display
        public int ProgressBarMiniLength = 100;    // mini display frame width, % of its normal width (the bar keeps its length)
        public bool RatingMiniDisplay;             // rating stars sit inside the progress bar's mini display, right of the bar
        public int ProgressBarMiniPadding = 10;    // space between the frame and its content, px
        public int PlayIconOffsetX, PlayIconOffsetY;     // extra centring of the play icon, px
        public int PauseIconOffsetX, PauseIconOffsetY;   // extra centring of the pause icon, px
        public int[] PlayerControlElementOffsetX = new int[36];
        public int[] PlayerControlElementOffsetY = new int[36];   // per-item offsets, px
        public bool[] IntegratedToolbarVisible = { true, true }; // 0 = Output Device + EQ Presets, 1 = Loudness
        public int[] IntegratedToolbarWidths = { 190, 160 };
        public int[] IntegratedToolbarHeights = { 48, 56 };
        public int IntegratedToolbarCornerRadius = 12;
        public int IntegratedToolbarStyle = -1; // -1 follow player bar; 0 flat; 1 neumorphic; 2 inset-active neumorphic; 3 icons only
        public int IntegratedToolbarNeumorphDistance = 6;
        public int IntegratedToolbarNeumorphStrength = 60;
        public int[] IntegratedToolbarPedestalHorizontalGap = { 4, 4 };
        public int[] IntegratedToolbarPedestalVerticalGap = { 4, 4 };
        public int[] IntegratedToolbarPedestalCornerRadius = { 18, 18 };
        public int[] IntegratedToolbarPedestalColorArgb =
        {
            Color.FromArgb(224, 224, 224).ToArgb(), Color.FromArgb(224, 224, 224).ToArgb()
        };
        public int IntegratedOutputPresetGap = 4;
        public int IntegratedOutputButtonWidthPercent = 50;
        public int IntegratedLoudnessHorizontalGap = 4;
        public int IntegratedLoudnessVerticalGap = 4;
        public int IntegratedToolbarIdleColorArgb = Color.FromArgb(224, 224, 224).ToArgb();
        public int IntegratedEqIconSize = 50;
        public int IntegratedOutputIconStretchHorizontal = 100;
        public int IntegratedOutputIconStretchVertical = 100;
        public int IntegratedEqIconOffsetX;
        public int IntegratedEqIconOffsetY;
        public int IntegratedEqIconColorArgb = Color.FromArgb(70, 70, 70).ToArgb();
        public int IntegratedEqActiveColorArgb = Color.FromArgb(150, 186, 232).ToArgb();
        public int IntegratedPresetsIconWidth = 35;
        public int IntegratedPresetsIconHeight = 50;
        public int IntegratedPresetsIconColorArgb = Color.FromArgb(70, 70, 70).ToArgb();
        public int IntegratedLoudnessToggleTextSize = 10;
        public int IntegratedLoudnessModeTextSize = 9;
        public int IntegratedLoudnessTextColorArgb = Color.Black.ToArgb();
        public string[] IntegratedLoudnessLabels = { "OFF", "ON", "\u03a9", "BASS", "MID", "TRE" };
        public int[] IntegratedLoudnessActiveColors =
        {
            Color.FromArgb(150, 150, 150).ToArgb(), Color.FromArgb(120, 190, 110).ToArgb(),
            Color.FromArgb(240, 170, 60).ToArgb(), Color.FromArgb(110, 160, 230).ToArgb(),
            Color.FromArgb(200, 140, 220).ToArgb(), Color.FromArgb(90, 195, 190).ToArgb()
        };
        public int ProgressBarTagOffsetY;                          // extra vertical offset of the tag text only, px
        public bool VolumeSliderNeumorphic;
        public int VolumeKnobColorArgb;           // neumorphic volume knob colour, 0 = automatic (matches the background)
        public int VolumeSliderThickness = 6;     // bar thickness, px
        public int ProgressBarTagInsetLeft;   // px taken from the left end of the tag text area
        public int ProgressBarTagInsetRight;  // px taken from the right end
        // Spaces in the player bar: element ids 24-33
        public bool[] SpacerExists = new bool[10];
        public int[] SpacerWidths = Enumerable.Repeat(20, 10).ToArray();
        public bool ShowPlaybackProgress = true;
        public int PlaybackProgressWidthPercent = 100; // legacy (replaced by ProgressBarWidth)
        public int ProgressBarWidth = 360;
        public int ProgressBarThickness = 6;
        public int PlayerBarProgressSpacing = 10;
        public int PlaybackTimeFontSize = 11;
        public bool ShowRemainingTime;
        public int BackgroundTopArgb = Color.FromArgb(224, 224, 224).ToArgb();
        public int BackgroundBottomArgb = Color.FromArgb(204, 204, 204).ToArgb();
        public bool BackgroundMiddleEnabled;
        public int BackgroundMiddleArgb = Color.FromArgb(214, 214, 214).ToArgb();
        // 0 = smooth (average loudness per slice, the original look), 1 = peaks (loudest sample per slice)
        public bool ShowRating = true;
        public int RatingStarSize = 22;
        public int RatingOffsetX;
        public int RatingOffsetY;
        public int RatingFilledArgb = Color.FromArgb(105, 105, 105).ToArgb();
        public int RatingEmptyArgb = Color.FromArgb(190, 190, 190).ToArgb();
        public bool RotateRating180;
        public int SettingsWindowX = int.MinValue;
        public int SettingsWindowY = int.MinValue;
        public int SettingsWindowWidth;
        public int SettingsWindowHeight;

        public GradientTheaterSettings Copy()
        {
            GradientTheaterSettings copy = (GradientTheaterSettings)MemberwiseClone();
            copy.PlayerControlButtonSizes = (int[])PlayerControlButtonSizes.Clone();
            copy.PlayerControlCornerPercents = (int[])PlayerControlCornerPercents.Clone();
            copy.PlayerControlSquareCornerRadii = (int[])PlayerControlSquareCornerRadii.Clone();
            copy.PlayerControlIconPercents = (int[])PlayerControlIconPercents.Clone();
            copy.PlayerControlIconOffsetX = (int[])PlayerControlIconOffsetX.Clone();
            copy.PlayerControlIconOffsetY = (int[])PlayerControlIconOffsetY.Clone();
            copy.PlayerControlOnColors = (int[])PlayerControlOnColors.Clone();
            copy.PlayerControlIconColorEnabled = (bool[])PlayerControlIconColorEnabled.Clone();
            copy.PlayerControlIconColors = (int[])PlayerControlIconColors.Clone();
            copy.PlayerControlFaceColors = (int[])PlayerControlFaceColors.Clone();
            copy.PlayerControlButtonVisible = (bool[])PlayerControlButtonVisible.Clone();
            copy.PlayerControlElementSides = (int[])PlayerControlElementSides.Clone();
            copy.PlayerControlElementSpacing = (int[])PlayerControlElementSpacing.Clone();
            copy.PlayerControlElementOrder = (int[])PlayerControlElementOrder.Clone();
            copy.PlayerControlCustomIcons = (string[])PlayerControlCustomIcons.Clone();
            copy.PlayerControlStateCustomIcons = (string[])PlayerControlStateCustomIcons.Clone();
            copy.CustomButtonExists = (bool[])CustomButtonExists.Clone();
            copy.CustomButtonActionTypes = (int[])CustomButtonActionTypes.Clone();
            copy.CustomButtonActionValues = (string[])CustomButtonActionValues.Clone();
            copy.CustomButtonNames = (string[])CustomButtonNames.Clone();
            copy.SpacerExists = (bool[])SpacerExists.Clone();
            copy.PlayerControlElementOffsetY = (int[])PlayerControlElementOffsetY.Clone();
            copy.PlayerControlElementOffsetX = (int[])PlayerControlElementOffsetX.Clone();
            copy.IntegratedToolbarVisible = (bool[])IntegratedToolbarVisible.Clone();
            copy.IntegratedToolbarWidths = (int[])IntegratedToolbarWidths.Clone();
            copy.IntegratedToolbarHeights = (int[])IntegratedToolbarHeights.Clone();
            copy.IntegratedToolbarPedestalHorizontalGap = (int[])IntegratedToolbarPedestalHorizontalGap.Clone();
            copy.IntegratedToolbarPedestalVerticalGap = (int[])IntegratedToolbarPedestalVerticalGap.Clone();
            copy.IntegratedToolbarPedestalCornerRadius = (int[])IntegratedToolbarPedestalCornerRadius.Clone();
            copy.IntegratedToolbarPedestalColorArgb = (int[])IntegratedToolbarPedestalColorArgb.Clone();
            copy.IntegratedOutputPresetGap = IntegratedOutputPresetGap;
            copy.IntegratedOutputButtonWidthPercent = IntegratedOutputButtonWidthPercent;
            copy.IntegratedLoudnessHorizontalGap = IntegratedLoudnessHorizontalGap;
            copy.IntegratedLoudnessVerticalGap = IntegratedLoudnessVerticalGap;
            copy.IntegratedToolbarIdleColorArgb = IntegratedToolbarIdleColorArgb;
            copy.IntegratedEqIconSize = IntegratedEqIconSize;
            copy.IntegratedOutputIconStretchHorizontal = IntegratedOutputIconStretchHorizontal;
            copy.IntegratedOutputIconStretchVertical = IntegratedOutputIconStretchVertical;
            copy.IntegratedEqIconOffsetX = IntegratedEqIconOffsetX;
            copy.IntegratedEqIconOffsetY = IntegratedEqIconOffsetY;
            copy.IntegratedEqIconColorArgb = IntegratedEqIconColorArgb;
            copy.IntegratedEqActiveColorArgb = IntegratedEqActiveColorArgb;
            copy.IntegratedPresetsIconWidth = IntegratedPresetsIconWidth;
            copy.IntegratedPresetsIconHeight = IntegratedPresetsIconHeight;
            copy.IntegratedPresetsIconColorArgb = IntegratedPresetsIconColorArgb;
            copy.IntegratedLoudnessToggleTextSize = IntegratedLoudnessToggleTextSize;
            copy.IntegratedLoudnessModeTextSize = IntegratedLoudnessModeTextSize;
            copy.IntegratedLoudnessTextColorArgb = IntegratedLoudnessTextColorArgb;
            copy.IntegratedLoudnessLabels = (string[])IntegratedLoudnessLabels.Clone();
            copy.IntegratedLoudnessActiveColors = (int[])IntegratedLoudnessActiveColors.Clone();
            copy.SpacerWidths = (int[])SpacerWidths.Clone();
            return copy;
        }
    }

    /// <summary>
    /// Writes plugin log messages to PlayerBarInMainPlayer\Logs\PlayerBarInMainPlayer.log.
    /// </summary>
    internal static class PluginLog
    {
        private const long MaximumLogBytes = 1024 * 1024;
        private static readonly object Sync = new object();
        private static string _logPath;
        public static volatile bool Enabled = true;

        public static void Initialise(string logDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
                throw new ArgumentException("A plugin log directory is required.", "logDirectory");

            try
            {
                Directory.CreateDirectory(logDirectory);
                lock (Sync)
                {
                    _logPath = Path.Combine(logDirectory, "PlayerBarInMainPlayer.log");
                    foreach (string legacyPath in new[]
                    {
                        Path.Combine(logDirectory, "Loudness.log"),
                        Path.Combine(logDirectory, "Loudness-error.log"),
                        Path.Combine(logDirectory, "GradientTheater.log"),
                        Path.Combine(logDirectory, "GradientTheater.old.log"),
                        Path.Combine(logDirectory, "NowPlayingSection.log"),
                        Path.Combine(logDirectory, "NowPlayingSection.old.log"),
                        Path.Combine(logDirectory, "GradientTheatreMode", "Logs", "GradientTheater.log"),
                        Path.Combine(logDirectory, "GradientTheatreMode", "Logs", "GradientTheater.old.log")
                    })
                    {
                        try { ImportLegacyLog(legacyPath); }
                        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Could not import legacy plugin log: " + ex); }
                    }
                }
            }
            catch (Exception ex)
            {
                lock (Sync) _logPath = null;
                System.Diagnostics.Debug.WriteLine("Could not initialize the PlayerBarInMainPlayer plugin log: " + ex);
            }
        }

        private static void ImportLegacyLog(string path)
        {
            if (string.Equals(path, _logPath, StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
                return;

            string content = File.ReadAllText(path);
            if (content.Length > 0)
            {
                File.AppendAllText(_logPath, Environment.NewLine + "--- Imported legacy log: " +
                    Path.GetFileName(path) + " ---" + Environment.NewLine + content);
            }
            File.Delete(path);
        }

        public static string LogPath
        {
            get { lock (Sync) return _logPath; }
        }

        public static void Delete()
        {
            lock (Sync)
            {
                if (string.IsNullOrWhiteSpace(_logPath))
                    throw new InvalidOperationException("The plugin log has not been initialized.");

                if (File.Exists(_logPath))
                    File.Delete(_logPath);
                string directory = Path.GetDirectoryName(_logPath);
                foreach (string oldLog in new[]
                {
                    Path.Combine(directory, "PlayerBarInMainPlayer.old.log"),
                    Path.Combine(directory, "NowPlayingSection.log"),
                    Path.Combine(directory, "NowPlayingSection.old.log"),
                    Path.Combine(directory, "GradientTheater.log"),
                    Path.Combine(directory, "GradientTheater.old.log"),
                    Path.Combine(directory, "Loudness.log"),
                    Path.Combine(directory, "Loudness-error.log"),
                    Path.Combine(directory, "GradientTheatreMode", "Logs", "GradientTheater.log"),
                    Path.Combine(directory, "GradientTheatreMode", "Logs", "GradientTheater.old.log")
                })
                {
                    if (File.Exists(oldLog))
                        File.Delete(oldLog);
                }
            }
        }

        public static void Message(string message)
        {
            Write(message);
        }

        public static void Error(string operation, Exception ex)
        {
            Write(operation + ": " + ex.GetType().Name + ": " + ex.Message +
                (ex.StackTrace != null ? Environment.NewLine + "    " +
                    ex.StackTrace.Replace(Environment.NewLine, Environment.NewLine + "    ") : string.Empty));
        }

        private static void Write(string text)
        {
            if (!Enabled)
                return;
            try
            {
                lock (Sync)
                {
                    if (_logPath != null)
                    {
                        FileInfo info = new FileInfo(_logPath);
                        if (info.Exists && info.Length > MaximumLogBytes)
                        {
                            string archive = Path.Combine(info.DirectoryName, "PlayerBarInMainPlayer.old.log");
                            if (File.Exists(archive))
                                File.Delete(archive);
                            File.Move(_logPath, archive);
                        }
                        File.AppendAllText(_logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff",
                            CultureInfo.InvariantCulture) + " [T" + Thread.CurrentThread.ManagedThreadId +
                            "] " + text + Environment.NewLine);
                        return;
                    }
                }
                System.Diagnostics.Debug.WriteLine("PlayerBarInMainPlayer " + text);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not write the PlayerBarInMainPlayer plugin log: " + ex);
            }
        }
    }

    public partial class Plugin
    {
        private static readonly int[] PlayerControlSettingIndices =
            { 0, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, -1, -1, -1, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 };
        private static readonly string[] PlayerControlNames =
        {
            "Previous track", "Play / pause", "Stop", "Next track", "Mute",
            "Equaliser", "Last.fm scrobbling", "Shuffle / Auto-DJ", "Repeat",
            "Mini player", "Large album art", "Volume", "Rating", "Progress bar",
            "Custom button 1", "Custom button 2", "Custom button 3", "Custom button 4", "Custom button 5",
            "Custom button 6", "Custom button 7", "Custom button 8", "Custom button 9", "Custom button 10"
        };
        private static readonly string[] PlayerLayoutElementNames =
        {
            "Previous", "Play / pause", "Stop", "Next", "Mute", "Equaliser",
            "Last.fm", "Shuffle / Auto-DJ", "Repeat", "Mini player", "Large art", "Volume", "Rating",
            "Progress bar",
            "Custom 1", "Custom 2", "Custom 3", "Custom 4", "Custom 5",
            "Custom 6", "Custom 7", "Custom 8", "Custom 9", "Custom 10"
        };

        private static bool IsCustomButtonElement(int element)
        {
            return element >= 14 && element < 24;
        }

        /// <summary>Elements that are real buttons in the layout editor: all but the retired mini player.</summary>
        private static bool IsEditorElement(int element)
        {
            return element >= 0 && element < 36 && element != 9 && element != 10;
        }

        private static bool IsSpacerElement(int element)
        {
            return element >= 24 && element < 34;
        }

        private static bool IsIntegratedToolbarElement(int element)
        {
            return element == 34 || element == 35;
        }

        private string LayoutElementLabel(int element)
        {
            if (IsSpacerElement(element))
                return "Space " + _settings.SpacerWidths[element - 24].ToString(CultureInfo.InvariantCulture) + " px";
            if (element == 34)
                return "Output Device + Equaliser";
            if (element == 35)
                return "Loudness";
            if (IsCustomButtonElement(element))
            {
                string name = _settings.CustomButtonNames[element - 14];
                return string.IsNullOrWhiteSpace(name) ? PlayerLayoutElementNames[element] : name.Trim();
            }
            return PlayerLayoutElementNames[element];
        }

        // ---- custom button actions ----
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, UIntPtr extraInfo);

        private static string[] _musicBeeCommandNames;
        private static Type _musicBeeCommandType;

        private static Delegate GetMusicBeeCommandDelegate()
        {
            object api = _fieldNameApi;
            if (api == null)
                return null;
            FieldInfo field = api.GetType().GetField("MB_InvokeCommand");
            return field != null ? field.GetValue(api) as Delegate : null;
        }

        /// <summary>The MusicBee commands the API exposes (read from the API at runtime). Empty when unavailable.</summary>
        internal static string[] GetMusicBeeCommandNames()
        {
            if (_musicBeeCommandNames != null)
                return _musicBeeCommandNames;
            string[] names = new string[0];
            try
            {
                Delegate command = GetMusicBeeCommandDelegate();
                if (command != null)
                {
                    MethodInfo invoke = command.GetType().GetMethod("Invoke");
                    ParameterInfo[] parameters = invoke != null ? invoke.GetParameters() : new ParameterInfo[0];
                    if (parameters.Length > 0 && parameters[0].ParameterType.IsEnum)
                    {
                        _musicBeeCommandType = parameters[0].ParameterType;
                        names = Enum.GetNames(_musicBeeCommandType);
                        Array.Sort(names, StringComparer.OrdinalIgnoreCase);
                    }
                }
                else
                    PluginLog.Message("MusicBee API has no MB_InvokeCommand; custom buttons can only send keyboard shortcuts");
            }
            catch (Exception ex)
            {
                PluginLog.Error("read MusicBee command list", ex);
            }
            _musicBeeCommandNames = names;
            return names;
        }

        internal static bool InvokeMusicBeeCommand(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return false;
                GetMusicBeeCommandNames();
                Delegate command = GetMusicBeeCommandDelegate();
                if (command == null || _musicBeeCommandType == null)
                    return false;
                object value = Enum.Parse(_musicBeeCommandType, name.Trim(), true);
                object result = command.DynamicInvoke(value, null);
                return !(result is bool) || (bool)result;
            }
            catch (Exception ex)
            {
                PluginLog.Error("run MusicBee command " + name, ex);
                return false;
            }
        }

        private static string CleanMenuText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            return text.Replace("&&", "\u0001").Replace("&", string.Empty).Replace("\u0001", "&").Trim();
        }

        private static void AddMenuItems(ToolStripItem item, string prefix, HashSet<ToolStripItem> seen,
            HashSet<string> paths, List<KeyValuePair<string, ToolStripItem>> result)
        {
            if (item == null || result.Count > 4000 || !seen.Add(item) || item is ToolStripSeparator)
                return;
            string text = CleanMenuText(item.Text);
            string path = prefix.Length == 0 ? text : (text.Length == 0 ? prefix : prefix + ": " + text);
            ToolStripDropDownItem dropDown = item as ToolStripDropDownItem;
            if (dropDown != null && dropDown.DropDownItems.Count > 0)
            {
                foreach (ToolStripItem child in dropDown.DropDownItems.Cast<ToolStripItem>().ToList())
                    AddMenuItems(child, path, seen, paths, result);
            }
            else if (text.Length > 0 && prefix.Length > 0 && paths.Add(path))
                result.Add(new KeyValuePair<string, ToolStripItem>(path, item));
        }

        private static void CollectToolStrips(Control parent, List<ToolStrip> strips)
        {
            foreach (Control child in parent.Controls.Cast<Control>().ToList())
            {
                ToolStrip strip = child as ToolStrip;
                if (strip != null)
                    strips.Add(strip);
                CollectToolStrips(child, strips);
            }
        }

        /// <summary>Every command of MusicBee's own menus ("Edit: Configure MusicBee Preferences"...) and where to click it.</summary>
        private static List<KeyValuePair<string, ToolStripItem>> ScanMenuItems()
        {
            List<KeyValuePair<string, ToolStripItem>> result = new List<KeyValuePair<string, ToolStripItem>>();
            HashSet<ToolStripItem> seen = new HashSet<ToolStripItem>();
            HashSet<string> paths = new HashSet<string>();
            List<Form> forms = Application.OpenForms.Cast<Form>().ToList();
            try
            {
                // MusicBee's main window, from the API's MB_GetWindowHandle
                FieldInfo handleField = _fieldNameApi != null ? _fieldNameApi.GetType().GetField("MB_GetWindowHandle") : null;
                Delegate handleLookup = handleField != null ? handleField.GetValue(_fieldNameApi) as Delegate : null;
                if (handleLookup != null)
                {
                    object handle = handleLookup.DynamicInvoke();
                    Form main = handle is IntPtr ? Control.FromHandle((IntPtr)handle) as Form : null;
                    if (main == null && handle is IntPtr)
                    {
                        Control root = Control.FromHandle((IntPtr)handle);
                        main = root != null ? root.FindForm() : null;
                    }
                    if (main != null && !forms.Contains(main))
                        forms.Insert(0, main);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error("find MusicBee main window", ex);
            }
            foreach (Form form in forms)
            {
                if (form.IsDisposed)
                    continue;
                List<ToolStrip> strips = new List<ToolStrip>();
                CollectToolStrips(form, strips);
                List<ToolStripItem> looseItems = new List<ToolStripItem>();
                for (Type type = form.GetType(); type != null && type != typeof(Form); type = type.BaseType)
                    foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public |
                        BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    {
                        object value;
                        try { value = field.GetValue(form); }
                        catch { continue; }
                        ToolStrip strip = value as ToolStrip;
                        if (strip != null && !strips.Contains(strip))
                            strips.Add(strip);
                        ToolStripItem item = value as ToolStripItem;
                        if (item != null)
                            looseItems.Add(item);
                    }
                foreach (ToolStrip strip in strips)
                    foreach (ToolStripItem item in strip.Items.Cast<ToolStripItem>().ToList())
                        AddMenuItems(item, string.Empty, seen, paths, result);
                foreach (ToolStripItem item in looseItems)
                    AddMenuItems(item, string.Empty, seen, paths, result);
            }
            return result;
        }

        private static bool _actionScanLogged;

        /// <summary>The entries of the custom button command list: API commands first, then MusicBee's menu commands.</summary>
        internal static List<string> GetMusicBeeActionEntries()
        {
            List<string> entries = new List<string>();
            string[] apiNames = new string[0]; // the API's Command enum only has NavigateTo and BanPicture: not listed
            int menuCount = 0;
            List<string> topLevel = new List<string>();
            try
            {
                foreach (KeyValuePair<string, ToolStripItem> pair in ScanMenuItems())
                {
                    entries.Add("[Menu] " + pair.Key);
                    menuCount++;
                    int colon = pair.Key.IndexOf(':');
                    string top = colon > 0 ? pair.Key.Substring(0, colon) : pair.Key;
                    if (!topLevel.Contains(top))
                        topLevel.Add(top);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error("scan MusicBee menus", ex);
            }
            if (!_actionScanLogged)
            {
                _actionScanLogged = true;
                PluginLog.Message("custom button commands found in MusicBee's menus: " +
                    menuCount.ToString(CultureInfo.InvariantCulture) + "; top-level menus: " + string.Join(", ", topLevel.ToArray()));
            }
            return entries;
        }

        /// <summary>Runs an entry of the command list: an API command or a click on a MusicBee menu item.</summary>
        internal static bool RunMusicBeeAction(string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                    return false;
                if (value.StartsWith("[Menu] ", StringComparison.Ordinal))
                {
                    string path = value.Substring(7);
                    foreach (KeyValuePair<string, ToolStripItem> pair in ScanMenuItems())
                        if (string.Equals(pair.Key, path, StringComparison.Ordinal))
                        {
                            pair.Value.PerformClick();
                            return true;
                        }
                    return false;
                }
                return InvokeMusicBeeCommand(value.StartsWith("[API] ", StringComparison.Ordinal)
                    ? value.Substring(6) : value);
            }
            catch (Exception ex)
            {
                PluginLog.Error("run MusicBee action " + value, ex);
                return false;
            }
        }

        private static bool TryParseShortcutKey(string token, out byte key)
        {
            key = 0;
            string t = token.Trim();
            if (t.Length == 0)
                return false;
            if (t.Length == 1 && char.IsLetterOrDigit(t[0]))
            {
                key = (byte)char.ToUpperInvariant(t[0]);
                return true;
            }
            switch (t.ToLowerInvariant())
            {
                case "enter": t = "Return"; break;
                case "esc": t = "Escape"; break;
                case "pageup": case "pgup": t = "Prior"; break;
                case "pagedown": case "pgdn": t = "Next"; break;
                case "backspace": t = "Back"; break;
                case "del": t = "Delete"; break;
                case "ins": t = "Insert"; break;
                case "plus": t = "Oemplus"; break;
                case "minus": t = "OemMinus"; break;
            }
            Keys parsed;
            if (!Enum.TryParse(t, true, out parsed) || (int)parsed <= 0 || (int)parsed > 255)
                return false;
            key = (byte)(int)parsed;
            return true;
        }

        /// <summary>Text for a key combination, e.g. Ctrl+Alt+M, as typed into the shortcut box.</summary>
        internal static string FormatShortcut(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            if (key == Keys.ControlKey || key == Keys.ShiftKey || key == Keys.Menu || key == Keys.None ||
                key == Keys.LWin || key == Keys.RWin)
                return null;
            List<string> parts = new List<string>();
            if ((keyData & Keys.Control) == Keys.Control) parts.Add("Ctrl");
            if ((keyData & Keys.Alt) == Keys.Alt) parts.Add("Alt");
            if ((keyData & Keys.Shift) == Keys.Shift) parts.Add("Shift");
            string name;
            if (key >= Keys.D0 && key <= Keys.D9) name = ((int)key - (int)Keys.D0).ToString(CultureInfo.InvariantCulture);
            else if (key == Keys.Next) name = "PageDown";
            else if (key == Keys.Prior) name = "PageUp";
            else if (key == Keys.Return) name = "Enter";
            else if (key == Keys.Escape) name = "Esc";
            else if (key == Keys.Back) name = "Backspace";
            else name = key.ToString();
            parts.Add(name);
            return string.Join("+", parts);
        }

        /// <summary>Sends a key combination such as "Ctrl+Alt+M" to the active window (MusicBee or a global hotkey).</summary>
        internal static bool SendKeyboardShortcut(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return false;
                List<byte> modifiers = new List<byte>();
                byte key = 0;
                foreach (string token in text.Split('+'))
                {
                    string t = token.Trim().ToLowerInvariant();
                    if (t == "ctrl" || t == "control") modifiers.Add(0x11);
                    else if (t == "alt") modifiers.Add(0x12);
                    else if (t == "shift") modifiers.Add(0x10);
                    else if (t == "win" || t == "windows" || t == "meta") modifiers.Add(0x5B);
                    else if (!TryParseShortcutKey(token, out key))
                        return false;
                }
                if (key == 0)
                    return false;
                const uint KeyUp = 0x0002;
                const uint Extended = 0x0001;
                bool extended = key == 0x25 || key == 0x26 || key == 0x27 || key == 0x28 ||
                    key == 0x21 || key == 0x22 || key == 0x23 || key == 0x24 || key == 0x2D || key == 0x2E;
                foreach (byte modifier in modifiers)
                    keybd_event(modifier, 0, 0, UIntPtr.Zero);
                keybd_event(key, 0, extended ? Extended : 0, UIntPtr.Zero);
                keybd_event(key, 0, (extended ? Extended : 0) | KeyUp, UIntPtr.Zero);
                for (int i = modifiers.Count - 1; i >= 0; i--)
                    keybd_event(modifiers[i], 0, KeyUp, UIntPtr.Zero);
                return true;
            }
            catch (Exception ex)
            {
                PluginLog.Error("send keyboard shortcut " + text, ex);
                return false;
            }
        }
        private MusicBeeApiInterface _api;
        private readonly Dictionary<Control, GradientTheaterPanel> _panels =
            new Dictionary<Control, GradientTheaterPanel>();
        private readonly GradientTheaterSettings _settings = new GradientTheaterSettings();
        private readonly System.Windows.Forms.Timer _audioTimer = new System.Windows.Forms.Timer { Interval = 250 };
        private string _settingsFilePath;
        private string _settingsDirectory;
        private static object _fieldNameApi;
        private static bool _fieldNameLookupLogged;

        public PluginInfo Initialise(IntPtr apiInterfacePtr)
        {
            _api = new MusicBeeApiInterface();
            _api.Initialise(apiInterfacePtr);
            _fieldNameApi = _api;
            LoadSettings();
            _settings.ShowPlayerControls = true;
            PluginLog.Initialise(Path.Combine(_settingsDirectory, "Logs"));
            PluginLog.Message("plugin started; log file: " + PluginLog.LogPath);
            if (!string.IsNullOrWhiteSpace(_settingsFilePath) && !File.Exists(_settingsFilePath))
                SaveSettings();
            _audioTimer.Tick += HandleAudioTimerTick;

            try { InitialiseToolbarTools(apiInterfacePtr); }
            catch (Exception ex) { PluginLog.Error("start toolbar tools", ex); }

            return new PluginInfo
            {
                PluginInfoVersion = PluginInfoVersion,
                Type = PluginType.PanelView,
                Name = "PlayerBarInMainPlayer",
                Description = "Customizable player bar with Equaliser, Loudness and Output Device controls.",
                Author = "NowPlayingBar-Plugin",
                TargetApplication = string.Empty,
                VersionMajor = 1,
                VersionMinor = 0,
                Revision = 0,
                MinInterfaceVersion = MinInterfaceVersion,
                MinApiRevision = MinApiRevision,
                ReceiveNotifications = ReceiveNotificationFlags.PlayerEvents,
                ConfigurationPanelHeight = 0
            };
        }

        public void Close(PluginCloseReason reason)
        {
            try { CloseToolbarTools(reason); }
            catch (Exception ex) { PluginLog.Error("close toolbar tools", ex); }

            _audioTimer.Stop();
            _audioTimer.Tick -= HandleAudioTimerTick;
            _audioTimer.Dispose();
            foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
            {
                item.Key.Disposed -= HandleHostDisposed;
                item.Key.VisibleChanged -= HandleHostVisibilityChanged;
                item.Key.SizeChanged -= HandleHostLayoutChanged;
                item.Value.Dispose();
            }
            _panels.Clear();
        }

        private void RefreshIntegratedToolbarPanels()
        {
            foreach (GradientTheaterPanel panel in _panels.Values.ToList())
            {
                if (panel.IsDisposed)
                    continue;
                if (panel.InvokeRequired && panel.IsHandleCreated)
                {
                    try
                    {
                        panel.BeginInvoke((Action)(() =>
                        {
                            if (!panel.IsDisposed)
                                panel.Invalidate();
                        }));
                    }
                    catch (Exception ex) { PluginLog.Error("refresh integrated toolbar", ex); }
                }
                else
                    panel.Invalidate();
            }
        }

        public int OnDockablePanelCreated(Control hostPanel)
        {
            if (hostPanel == null || hostPanel.IsDisposed) return 0;
            if (hostPanel.InvokeRequired)
            {
                hostPanel.Invoke((MethodInvoker)(() => AddTheaterPanel(hostPanel)));
                return 0;
            }
            AddTheaterPanel(hostPanel);
            return 0;
        }

        private void AddTheaterPanel(Control hostPanel)
        {
            if (hostPanel.IsDisposed || _panels.ContainsKey(hostPanel))
                return;

            GradientTheaterPanel panel = new GradientTheaterPanel(_api)
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                AutoSize = false,
                OutputDeviceText = outputDevice.BarText,
                OutputDeviceCycle = outputDevice.BarCycle,
                OutputDeviceIconPath = outputDevice.BarIconPath,
                EqualiserText = equaliser.BarText,
                EqualiserCycle = equaliser.BarCycle,
                EqualiserIconPath = equaliser.BarIconPath,
                LoudnessMode = () => loudness.CurrentMode,
                LoudnessSelectMode = loudness.SelectMode,
                LoudnessToggle = loudness.ToggleEnabled,
                LoudnessCycle = loudness.CycleMode
            };
            panel.SettingsRequested = () => ShowSettings(hostPanel);
            panel.ArtworkPopupChanged = (size, offsetX, offsetY) =>
            {
                _settings.ArtworkPopupSize = Math.Max(200, Math.Min(3000, size));
                _settings.ArtworkPopupOffsetX = Math.Max(-4000, Math.Min(4000, offsetX));
                _settings.ArtworkPopupOffsetY = Math.Max(-4000, Math.Min(4000, offsetY));
                SaveSettings();
            };
            panel.TimeDisplayModeChanged = remaining =>
            {
                _settings.ShowRemainingTime = remaining;
                if (!SaveSettings())
                    MessageBox.Show(hostPanel, "The time display preference could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                foreach (GradientTheaterPanel openPanel in _panels.Values)
                    if (!openPanel.IsDisposed)
                        openPanel.ApplySettings(_settings);
            };
            _panels.Add(hostPanel, panel);
            hostPanel.Controls.Add(panel);
            panel.SetSettings(_settings);
            panel.RefreshVolume();
            hostPanel.BackColor = Color.FromArgb(204, 204, 204);
            hostPanel.Disposed += HandleHostDisposed;
            hostPanel.VisibleChanged += HandleHostVisibilityChanged;
            hostPanel.SizeChanged += HandleHostLayoutChanged;
            panel.RefreshTrack(true);
            UpdatePanelVisibility(hostPanel, panel);
            UpdateAudioTimer();
        }

        private void HandleHostDisposed(object sender, EventArgs e)
        {
            Control host = sender as Control;
            if (host == null || !_panels.TryGetValue(host, out GradientTheaterPanel panel))
                return;

            host.Disposed -= HandleHostDisposed;
            host.VisibleChanged -= HandleHostVisibilityChanged;
            host.SizeChanged -= HandleHostLayoutChanged;
            _panels.Remove(host);
            panel.Dispose();
            UpdateAudioTimer();
        }

        private void HandleHostVisibilityChanged(object sender, EventArgs e)
        {
            UpdateAudioTimer();
        }

        private void HandleHostLayoutChanged(object sender, EventArgs e)
        {
            Control host = sender as Control;
            if (host != null && _panels.TryGetValue(host, out GradientTheaterPanel panel))
                UpdatePanelVisibility(host, panel);
        }

        private void UpdatePanelVisibility(Control host, GradientTheaterPanel panel)
        {
            if (host.IsDisposed || panel.IsDisposed)
                return;

            panel.Visible = host.Visible && host.ClientSize.Width > 0 && host.ClientSize.Height > 0;
            if (panel.Visible)
                panel.Invalidate();
            UpdateAudioTimer();
        }

        private void UpdateAudioTimer()
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed && panel.Visible)
                {
                    _audioTimer.Start();
                    return;
                }
            _audioTimer.Stop();
        }

        private void HandleAudioTimerTick(object sender, EventArgs e)
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed && panel.Visible)
                    panel.UpdateProgress();
        }

        private void TracePluginError(string operation, Exception ex)
        {
            PluginLog.Error(operation, ex);
        }

        private void TracePluginMessage(string message)
        {
            PluginLog.Message(message);
        }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            ReceiveToolbarNotification(sourceFileUrl, type);

            if (type == NotificationType.TrackChanged || type == NotificationType.PlayStateChanged ||
                type == NotificationType.NowPlayingArtworkReady || type == NotificationType.RatingChanged)
            {
                bool refreshArtwork = type == NotificationType.TrackChanged ||
                    type == NotificationType.NowPlayingArtworkReady;
                foreach (GradientTheaterPanel panel in new List<GradientTheaterPanel>(_panels.Values))
                    if (!panel.IsDisposed)
                        panel.RefreshTrack(refreshArtwork);
            }
            if (type == NotificationType.VolumeLevelChanged || type == NotificationType.VolumeMuteChanged)
            {
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                        panel.RefreshVolume();
            }
            if (type == NotificationType.PlayStateChanged || type == NotificationType.TrackChanged)
                UpdateAudioTimer();
            if (type == NotificationType.PlayerEqualiserOnOffChanged || type == NotificationType.PluginStartup)
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                        panel.Invalidate();
        }

        private void ShowSettings(Control owner)
        {
            Form form = new Form
            {
                Text = "PlayerBarInMainPlayer settings",
                FormBorderStyle = FormBorderStyle.Sizable,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(
                    _settings.SettingsWindowWidth > 0 ? _settings.SettingsWindowWidth : 920,
                    _settings.SettingsWindowHeight > 0 ? _settings.SettingsWindowHeight : 700),
                MinimumSize = new Size(700, 500),
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f),
                MinimizeBox = false,
                MaximizeBox = true,
                ShowInTaskbar = false
            };
            if (_settings.SettingsWindowX != int.MinValue && _settings.SettingsWindowY != int.MinValue)
            {
                Rectangle workingArea = Screen.FromControl(owner).WorkingArea;
                Rectangle bounds = new Rectangle(_settings.SettingsWindowX, _settings.SettingsWindowY,
                    Math.Max(form.MinimumSize.Width, _settings.SettingsWindowWidth),
                    Math.Max(form.MinimumSize.Height, _settings.SettingsWindowHeight));
                bounds.Width = Math.Min(bounds.Width, workingArea.Width);
                bounds.Height = Math.Min(bounds.Height, workingArea.Height);
                bounds.X = Math.Max(workingArea.Left, Math.Min(bounds.X, workingArea.Right - bounds.Width));
                bounds.Y = Math.Max(workingArea.Top, Math.Min(bounds.Y, workingArea.Bottom - bounds.Height));
                form.StartPosition = FormStartPosition.Manual;
                form.Bounds = bounds;
            }
            bool reopenSettingsAfterLoad = false;
            using (form)
            using (TabControl tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = Color.White })
            {
                form.FormClosing += delegate
                {
                    Rectangle bounds = form.WindowState == FormWindowState.Normal
                        ? form.Bounds : form.RestoreBounds;
                    _settings.SettingsWindowX = bounds.X;
                    _settings.SettingsWindowY = bounds.Y;
                    _settings.SettingsWindowWidth = bounds.Width;
                    _settings.SettingsWindowHeight = bounds.Height;
                    SaveSettings();
                };
                Panel playerPage = CreateSettingsPage(tabs, "Player controls", true);
                FlowLayoutPanel[] playerColumns = (FlowLayoutPanel[])playerPage.Tag;
                FlowLayoutPanel playerCards = playerColumns[0];
                FlowLayoutPanel playerRight = playerColumns[1];












                Panel playerControlSpacing = CreateSlider(_settings.PlayerControlSpacing, 0, 80, "px", 1);
                Panel playerControlsOffsetX = CreateSlider(_settings.PlayerControlsHorizontalOffset, -600, 600, "px", 5);
                Panel playerControlsOffsetY = CreateSlider(_settings.PlayerControlsVerticalOffset, -150, 150, "px", 2);
                ComboBox playerButtonStyle = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Width = 220,
                    Items = { "Flat (standard)", "Neumorphic (soft shadows)", "Icons only (no button)" },
                    SelectedIndex = Math.Max(0, Math.Min(2, _settings.PlayerBarButtonStyle))
                };












                Panel neumorphDistance = CreateSlider(_settings.PlayerBarNeumorphDistance, 2, 20, "px", 1);
                Panel iconRoundness = CreateSlider(_settings.PlayerBarIconRoundness, 0, 100, "%", 5);
                Panel neumorphStrength = CreateSlider(_settings.PlayerBarNeumorphStrength, 10, 100, "%", 5);
                FlowLayoutPanel playerLayoutEditor = CreatePlayerLayoutEditor();






                Button deletePluginLog = new Button { Text = "Delete plugin log", Width = 125, Height = 30 };
                deletePluginLog.Click += delegate
                {
                    if (MessageBox.Show("Delete the PlayerBarInMainPlayer plugin log and its rotated archive?",
                        "Delete plugin log", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;
                    try
                    {
                        PluginLog.Delete();
                        deletePluginLog.Text = "Plugin log deleted";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not delete the plugin log:\n" + ex.Message,
                            "Delete plugin log", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                CheckBox loggingEnabled = CreateSettingCheckBox("Enable plugin log", _settings.LoggingEnabled);






























                AddSettingsCard(playerCards, "Player controls", new[] {
                    new KeyValuePair<string, Control>("Button style (all buttons)", playerButtonStyle),
                    new KeyValuePair<string, Control>("Shadow distance", neumorphDistance),
                    new KeyValuePair<string, Control>("Icon roundness (0 = sharp, 100 = soft)", iconRoundness),
                    new KeyValuePair<string, Control>("Shadow strength", neumorphStrength),
                    new KeyValuePair<string, Control>("Spacing between buttons", playerControlSpacing),
                    new KeyValuePair<string, Control>("Horizontal offset", playerControlsOffsetX),
                    new KeyValuePair<string, Control>("Vertical offset", playerControlsOffsetY)
                });
                AddSettingsCard(playerCards, "Buttons (click to configure; drag to reorder)",
                    new[] { new KeyValuePair<string, Control>(null, playerLayoutEditor) });
                
                
                
                
                


                
                
                
                
                
                
                
                Panel miniCorners = CreateSlider(_settings.MiniDisplayCornerRadius, 0, 200, "px", 2);
                Panel miniLength = CreateSlider(_settings.ProgressBarMiniLength, 100, 300, "%", 5);
                CheckBox miniShowBorder = CreateSettingCheckBox("Show mini display border", _settings.MiniDisplayShowBorder);
                ComboBox miniBorderStyle = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Width = 220,
                    Items = { "Gradient border (flat)", "Neumorphic", "Neumorphic w/ inside" },
                    SelectedIndex = Math.Max(0, Math.Min(2, _settings.MiniDisplayBorderStyle))
                };
                Panel miniBorderWidth = CreateSlider(_settings.MiniDisplayBorderWidth, 0, 30, "px", 1);
                Panel miniNeumorphDistance = CreateSlider(_settings.MiniDisplayNeumorphDistance, 2, 30, "px", 1);
                Button miniBorderTop = CreateColorButton(Color.FromArgb(_settings.MiniDisplayBorderTopArgb));
                Button miniBorderBottom = CreateColorButton(Color.FromArgb(_settings.MiniDisplayBorderBottomArgb));
                CheckBox miniBorderMiddleOn = CreateSettingCheckBox("Use", _settings.MiniDisplayBorderMiddleEnabled);
                Button miniBorderMiddle = CreateColorButton(Color.FromArgb(_settings.MiniDisplayBorderMiddleArgb));
                CheckBox miniFillEnabled = CreateSettingCheckBox("Use mini display inside gradient", _settings.MiniDisplayFillEnabled);
                Button miniFillTop = CreateColorButton(Color.FromArgb(_settings.MiniDisplayFillTopArgb));
                Button miniFillBottom = CreateColorButton(Color.FromArgb(_settings.MiniDisplayFillBottomArgb));
                CheckBox miniFillMiddleOn = CreateSettingCheckBox("Use", _settings.MiniDisplayFillMiddleEnabled);
                Button miniFillMiddle = CreateColorButton(Color.FromArgb(_settings.MiniDisplayFillMiddleArgb));
                Button backgroundTop = CreateColorButton(Color.FromArgb(_settings.BackgroundTopArgb));
                Button backgroundBottom = CreateColorButton(Color.FromArgb(_settings.BackgroundBottomArgb));
                CheckBox backgroundMiddleOn = CreateSettingCheckBox("Use", _settings.BackgroundMiddleEnabled);
                Button backgroundMiddle = CreateColorButton(Color.FromArgb(_settings.BackgroundMiddleArgb));
                AddSettingsCard(playerRight, "Player bar background gradient", new[] {
                    new KeyValuePair<string, Control>("Top color", backgroundTop),
                    new KeyValuePair<string, Control>("Middle color", CreateMiddleRow(backgroundMiddleOn, backgroundMiddle)),
                    new KeyValuePair<string, Control>("Bottom color", backgroundBottom)
                });
                AddSettingsCard(playerRight, "Mini display (progress bar frame)", new[] {
                    new KeyValuePair<string, Control>("Display length (100% = normal)", miniLength),
                    new KeyValuePair<string, Control>("Corner radius", miniCorners),
                    new KeyValuePair<string, Control>(null, CreateSettingsGroup("Mini display border", new[] {
                        new KeyValuePair<string, Control>("Border visibility", miniShowBorder),
                        new KeyValuePair<string, Control>("Border style", miniBorderStyle),
                        new KeyValuePair<string, Control>("Border width", miniBorderWidth),
                        new KeyValuePair<string, Control>("Shadow distance", miniNeumorphDistance),
                        new KeyValuePair<string, Control>("Top color", miniBorderTop),
                        new KeyValuePair<string, Control>("Middle color", CreateMiddleRow(miniBorderMiddleOn, miniBorderMiddle)),
                        new KeyValuePair<string, Control>("Bottom color", miniBorderBottom)
                    }, 34, 46f)),
                    new KeyValuePair<string, Control>(null, CreateSettingsGroup("Mini display inside", new[] {
                        new KeyValuePair<string, Control>("Inside gradient", miniFillEnabled),
                        new KeyValuePair<string, Control>("Top color", miniFillTop),
                        new KeyValuePair<string, Control>("Middle color", CreateMiddleRow(miniFillMiddleOn, miniFillMiddle)),
                        new KeyValuePair<string, Control>("Bottom color", miniFillBottom)
                    }, 34, 46f))
                });
                Button pairingDevicesSettings = new Button
                {
                    Text = "Open Pairing & Devices settings...",
                    AutoSize = true,
                    MinimumSize = new Size(230, 34),
                    Margin = new Padding(0, 4, 0, 4)
                };
                pairingDevicesSettings.Click += delegate { RequestSettingsWindow(); };
                AddSettingsCard(playerRight, "Integrated toolbar tools", new[] {
                    new KeyValuePair<string, Control>(null, pairingDevicesSettings)
                });
                

                Button load = new Button { Text = "Load settings...", Width = 118, Height = 32, Anchor = AnchorStyles.Left | AnchorStyles.Top };
                Button cancel = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Width = 92, Height = 32, Anchor = AnchorStyles.Right | AnchorStyles.Top };
                Button save = new Button { Text = "Save settings", Width = 120, Height = 32, Anchor = AnchorStyles.Right | AnchorStyles.Top, BackColor = Color.FromArgb(45, 93, 160), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                Label saveStatus = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    ForeColor = Color.FromArgb(70, 120, 80),
                    Location = new Point(144, 15),
                    Size = new Size(520, 32),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                ToolTip settingsLocationTip = new ToolTip();
                form.Disposed += delegate { settingsLocationTip.Dispose(); };
                load.Location = new Point(14, 15);
                cancel.Location = new Point(footer.ClientSize.Width - 230, 15);
                save.Location = new Point(footer.ClientSize.Width - 128, 15);
                footer.Controls.Add(load);
                footer.Controls.Add(saveStatus);
                footer.Controls.Add(cancel);
                footer.Controls.Add(save);
                footer.Resize += delegate
                {
                    cancel.Location = new Point(footer.ClientSize.Width - 230, 15);
                    save.Location = new Point(footer.ClientSize.Width - 128, 15);
                };

                form.Controls.Add(tabs);
                form.Controls.Add(footer);
                form.CancelButton = cancel;
                Action<bool> updateSaveStatus = delegate(bool saved)
                {
                    if (saved)
                    {
                        saveStatus.ForeColor = Color.FromArgb(70, 120, 80);
                        saveStatus.Text = "Saved: " + _settingsFilePath;
                        settingsLocationTip.SetToolTip(saveStatus, _settingsFilePath);
                    }
                    else
                    {
                        saveStatus.ForeColor = Color.FromArgb(180, 55, 55);
                        saveStatus.Text = "Could not save settings; check the MusicBee log";
                    }
                };

                Action applyControls = delegate
                {
                    _settings.BackgroundTopArgb = ((Color)backgroundTop.Tag).ToArgb();
                    _settings.BackgroundBottomArgb = ((Color)backgroundBottom.Tag).ToArgb();
                    _settings.BackgroundMiddleEnabled = backgroundMiddleOn.Checked;
                    _settings.BackgroundMiddleArgb = ((Color)backgroundMiddle.Tag).ToArgb();
                    _settings.MiniDisplayCornerRadius = SliderValue(miniCorners);
                    _settings.ProgressBarMiniLength = SliderValue(miniLength);
                    _settings.MiniDisplayShowBorder = miniShowBorder.Checked;
                    _settings.MiniDisplayBorderStyle = Math.Max(0, miniBorderStyle.SelectedIndex);
                    _settings.MiniDisplayBorderWidth = SliderValue(miniBorderWidth);
                    _settings.MiniDisplayNeumorphDistance = SliderValue(miniNeumorphDistance);
                    _settings.MiniDisplayBorderTopArgb = ((Color)miniBorderTop.Tag).ToArgb();
                    _settings.MiniDisplayBorderBottomArgb = ((Color)miniBorderBottom.Tag).ToArgb();
                    _settings.MiniDisplayBorderMiddleEnabled = miniBorderMiddleOn.Checked;
                    _settings.MiniDisplayBorderMiddleArgb = ((Color)miniBorderMiddle.Tag).ToArgb();
                    _settings.MiniDisplayFillEnabled = miniFillEnabled.Checked;
                    _settings.MiniDisplayFillTopArgb = ((Color)miniFillTop.Tag).ToArgb();
                    _settings.MiniDisplayFillBottomArgb = ((Color)miniFillBottom.Tag).ToArgb();
                    _settings.MiniDisplayFillMiddleEnabled = miniFillMiddleOn.Checked;
                    _settings.MiniDisplayFillMiddleArgb = ((Color)miniFillMiddle.Tag).ToArgb();
                    _settings.LoggingEnabled = loggingEnabled.Checked;
                    PluginLog.Enabled = _settings.LoggingEnabled;
                    _settings.ShowPlayerControls = true;
                    _settings.PlayerControlSpacing = SliderValue(playerControlSpacing);
                    _settings.PlayerControlsHorizontalOffset = SliderValue(playerControlsOffsetX);
                    _settings.PlayerControlsVerticalOffset = SliderValue(playerControlsOffsetY);
                    _settings.PlayerBarButtonStyle = Math.Max(0, playerButtonStyle.SelectedIndex);
                    _settings.PlayerBarNeumorphDistance = SliderValue(neumorphDistance);
                    _settings.PlayerBarIconRoundness = SliderValue(iconRoundness);
                    _settings.PlayerBarNeumorphStrength = SliderValue(neumorphStrength);
                    foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
                        item.Value.ApplySettings(_settings);
                    UpdatePlayerLayoutEditor(playerLayoutEditor);
                    updateSaveStatus(SaveSettings());
                };
                save.Click += delegate
                {
                    applyControls();
                    SaveSettingsAs(form);
                };
                load.Click += delegate
                {
                    using (OpenFileDialog dialog = new OpenFileDialog
                    {
                        Title = "Load PlayerBarInMainPlayer settings",
                        Filter = "Settings profiles (*.profile)|*.profile|Settings files (*.settings;*.txt)|*.settings;*.txt|All files (*.*)|*.*",
                        CheckFileExists = true,
                        Multiselect = false,
                        InitialDirectory = Path.Combine(_settingsDirectory, "Profiles")
                    })
                    {
                        if (dialog.ShowDialog(form) != DialogResult.OK)
                            return;

                        GradientTheaterSettings beforeLoad = _settings.Copy();
                        CopySettings(new GradientTheaterSettings(), _settings);
                        if (!LoadSettings(dialog.FileName))
                        {
                            CopySettings(beforeLoad, _settings);
                            MessageBox.Show(form, "Could not load the selected settings file.",
                                "Load settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
                            if (!item.Value.IsDisposed)
                                item.Value.ApplySettings(_settings);
                        if (!SaveSettings())
                            MessageBox.Show(form, "The selected settings were loaded, but could not be saved to the active settings location.",
                                "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        reopenSettingsAfterLoad = true;
                        form.DialogResult = DialogResult.Abort;
                    }
                };
                Panel[] settingsSliders = new[] {
                    playerControlsOffsetX, playerControlsOffsetY, neumorphDistance, iconRoundness, neumorphStrength,
                    miniCorners, miniBorderWidth, miniNeumorphDistance, miniLength
                };
                foreach (Panel slider in settingsSliders)
                    ((TrackBar)slider.Tag).ValueChanged += delegate { applyControls(); };
                ((TrackBar)playerControlSpacing.Tag).ValueChanged += delegate
                {
                    int spacing = SliderValue(playerControlSpacing);
                    for (int i = 0; i < _settings.PlayerControlElementSpacing.Length; i++)
                        _settings.PlayerControlElementSpacing[i] = spacing;
                    applyControls();
                };
                foreach (CheckBox miniCheck in new[] { miniShowBorder, miniBorderMiddleOn, miniFillEnabled, miniFillMiddleOn, backgroundMiddleOn })
                    miniCheck.CheckedChanged += delegate { applyControls(); };
                miniBorderStyle.SelectedIndexChanged += delegate { applyControls(); };
                foreach (Button miniColor in new[] { miniBorderTop, miniBorderBottom, miniBorderMiddle, miniFillTop, miniFillBottom, miniFillMiddle, backgroundTop, backgroundMiddle, backgroundBottom })
                {
                    Button pickedMini = miniColor;
                    pickedMini.Click += delegate
                    {
                        ChooseColor(pickedMini);
                        applyControls();
                    };
                }
                loggingEnabled.CheckedChanged += delegate { applyControls(); };
                playerButtonStyle.SelectedIndexChanged += delegate { applyControls(); };

                form.ShowDialog(owner);
            }
            if (reopenSettingsAfterLoad && !owner.IsDisposed && owner.IsHandleCreated)
                owner.BeginInvoke(new Action(() => ShowSettings(owner)));
        }

        private void ShowPlayerButtonSettings(int action)
        {
            // live preview: changes are applied while the dialog is open; Cancel restores this snapshot
            GradientTheaterSettings snapshot = _settings.Copy();
            int settingIndex = PlayerControlSettingIndices[action];
            string[] stateNames = GetPlayerControlStateNames(action);
            // 9 rows of 46 px (spacing row 52) + padding + footer, plus the state-icon list when there is one.
            bool isCustom = IsCustomButtonElement(action);
            int customIndex = action - 14;
            int dialogHeight = 590 + (stateNames.Length > 0 ? Math.Max(42, stateNames.Length * 36) : 0) +
                (isCustom ? 3 * 46 + 20 : 0) + (action == 10 ? 12 * 46 : 0) + (action == 1 ? 4 * 46 : 0) + OnColorSlots(action).Length * 46 + 46;
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = (isCustom ? LayoutElementLabel(action) : PlayerControlNames[action]) + " settings",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(620, dialogHeight),
                MinimumSize = new Size(620, dialogHeight),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2,
                RowCount = 8
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < 7; i++)
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                CheckBox visible = CreateSettingCheckBox("Visible", _settings.PlayerControlButtonVisible[action]);
                Panel size = CreateSlider(_settings.PlayerControlButtonSizes[settingIndex], 20, 100, "px", 2);
                Panel shape = CreateSlider(_settings.PlayerControlCornerPercents[settingIndex], 0, 100, "% round", 5);
                Panel squareCornerRadius = CreateSlider(
                    _settings.PlayerControlSquareCornerRadii[settingIndex], 0, 50, "px", 1);
                Panel icon = CreateSlider(_settings.PlayerControlIconPercents[settingIndex], 20, 80, "% size", 5);
                Panel iconX = CreateSlider(_settings.PlayerControlIconOffsetX[settingIndex], -50, 50, "px", 2);
                Panel iconY = CreateSlider(_settings.PlayerControlIconOffsetY[settingIndex], -50, 50, "px", 2);
                Panel spacing = CreateSpacingSelector(_settings.PlayerControlElementSpacing[action]);
                TextBox[] stateIconPaths = new TextBox[stateNames.Length];
                FlowLayoutPanel stateIconEditors = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    Height = stateNames.Length * 36
                };
                for (int state = 0; state < stateNames.Length; state++)
                {
                    int selectedState = state;
                    int iconIndex = action * 3 + state;
                    Panel iconRow = new Panel { Width = 340, Height = 32, Margin = new Padding(0, 0, 0, 3) };
                    TextBox iconPath = new TextBox
                    {
                        Text = _settings.PlayerControlStateCustomIcons[iconIndex],
                        Location = new Point(0, 3),
                        Width = 230,
                        ReadOnly = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right
                    };
                    Button chooseStateIcon = new Button
                    {
                        Text = stateNames[state] + "...",
                        Location = new Point(235, 1),
                        Width = 95,
                        Height = 28,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    chooseStateIcon.Click += delegate
                    {
                        using (OpenFileDialog iconDialog = new OpenFileDialog
                        {
                            Title = "Choose icon for " + stateNames[selectedState],
                            Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                            CheckFileExists = true,
                            Multiselect = false
                        })
                            if (iconDialog.ShowDialog(dialog) == DialogResult.OK)
                                iconPath.Text = iconDialog.FileName;
                    };
                    iconRow.Resize += delegate
                    {
                        iconPath.Width = Math.Max(100, iconRow.ClientSize.Width - chooseStateIcon.Width - 8);
                        chooseStateIcon.Location = new Point(iconRow.ClientSize.Width - chooseStateIcon.Width, 1);
                    };
                    iconRow.Controls.Add(iconPath);
                    iconRow.Controls.Add(chooseStateIcon);
                    stateIconEditors.Controls.Add(iconRow);
                    stateIconPaths[state] = iconPath;
                }
                TextBox customIconPath = new TextBox
                {
                    Text = _settings.PlayerControlCustomIcons[action],
                    Dock = DockStyle.Fill,
                    ReadOnly = true
                };
                Button chooseIcon = new Button { Text = "Choose...", Width = 90, Dock = DockStyle.Right };
                chooseIcon.Click += delegate
                {
                    using (OpenFileDialog iconDialog = new OpenFileDialog
                    {
                        Title = "Choose a button icon",
                        Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                        CheckFileExists = true,
                        Multiselect = false
                    })
                        if (iconDialog.ShowDialog(dialog) == DialogResult.OK)
                            customIconPath.Text = iconDialog.FileName;
                };
                Panel customIconRow = new Panel { Dock = DockStyle.Fill };
                Button clearIcon = new Button { Text = "Clear", Width = 70, Dock = DockStyle.Right };
                clearIcon.Click += delegate { customIconPath.Clear(); };
                customIconRow.Controls.Add(customIconPath);
                customIconRow.Controls.Add(chooseIcon);
                customIconRow.Controls.Add(clearIcon);
                List<Control> editorList = new List<Control>();
                List<string> labelList = new List<string>();
                TextBox customName = null;
                ComboBox actionType = null;
                TextBox shortcutBox = null;
                bool removeRequested = false;
                if (isCustom)
                {
                    customName = new TextBox
                    {
                        Text = _settings.CustomButtonNames[customIndex],
                        Dock = DockStyle.Fill,
                        MaxLength = 40
                    };
                    actionType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                    actionType.Items.AddRange(new object[] { "Nothing", "Keyboard shortcut" });
                    actionType.SelectedIndex = _settings.CustomButtonActionTypes[customIndex] == 1 ? 1 : 0;
                    shortcutBox = new TextBox
                    {
                        Dock = DockStyle.Fill,
                        ReadOnly = true,
                        BackColor = Color.White,
                        Text = _settings.CustomButtonActionTypes[customIndex] == 1
                            ? _settings.CustomButtonActionValues[customIndex] : string.Empty
                    };
                    shortcutBox.KeyDown += delegate(object sender, KeyEventArgs e)
                    {
                        string text = Plugin.FormatShortcut(e.KeyData);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        if (text != null)
                            shortcutBox.Text = text;
                    };
                    Button clearShortcut = new Button { Text = "Clear", Width = 70, Dock = DockStyle.Right };
                    clearShortcut.Click += delegate { shortcutBox.Clear(); };
                    Panel shortcutRow = new Panel { Dock = DockStyle.Fill };
                    shortcutRow.Controls.Add(shortcutBox);
                    shortcutRow.Controls.Add(clearShortcut);
                    ComboBox typeBox = actionType;
                    Action updateActionRows = delegate
                    {
                        shortcutRow.Enabled = typeBox.SelectedIndex == 1;
                    };
                    actionType.SelectedIndexChanged += delegate { updateActionRows(); };
                    updateActionRows();
                    editorList.Add(customName);
                    labelList.Add("Button name (hover text)");
                    editorList.Add(actionType);
                    labelList.Add("When clicked");
                    editorList.Add(shortcutRow);
                    labelList.Add("Keyboard shortcut (click, then press keys)");
                }
                editorList.AddRange(new Control[] { visible, size, shape, squareCornerRadius, icon, iconX, iconY, spacing, customIconRow });
                labelList.AddRange(new[] { "Show this button", "Button size", "Button roundness",
                    "Square corner radius", "Icon size", "Icon horizontal offset", "Icon vertical offset",
                    "Spacing after this item (px)", "Custom icon file" });
                CheckBox iconColorEnabled = CreateSettingCheckBox(
                    "Use", _settings.PlayerControlIconColorEnabled[settingIndex]);
                Button iconColorButton = CreateColorButton(
                    Color.FromArgb(_settings.PlayerControlIconColors[settingIndex]));
                iconColorButton.Enabled = iconColorEnabled.Checked;
                iconColorEnabled.CheckedChanged += delegate
                {
                    iconColorButton.Enabled = iconColorEnabled.Checked;
                };
                editorList.Add(CreateMiddleRow(iconColorEnabled, iconColorButton));
                labelList.Add("Custom icon colour");
                // toggle buttons: the face colour while the button is on
                int[] onColorSlots = OnColorSlots(action);
                string[] onColorLabels = action == 7 ? new[] { "Button colour: shuffle on", "Button colour: Auto-DJ" }
                    : action == 8 ? new[] { "Button colour: repeat all", "Button colour: repeat one" }
                    : new[] { "Button colour when on" };
                Button[] onColorButtons = new Button[onColorSlots.Length];
                for (int slot = 0; slot < onColorSlots.Length; slot++)
                {
                    onColorButtons[slot] = CreateColorButton(Color.FromArgb(255,
                        Color.FromArgb(_settings.PlayerControlOnColors[onColorSlots[slot]])));
                    editorList.Add(onColorButtons[slot]);
                    labelList.Add(onColorLabels[Math.Min(slot, onColorLabels.Length - 1)]);
                }
                // normal face colour of this button (Default = the automatic look of the button style)
                bool faceCustom = _settings.PlayerControlFaceColors[settingIndex] != 0;
                Button faceColorButton = CreateColorButton(faceCustom
                    ? Color.FromArgb(255, Color.FromArgb(_settings.PlayerControlFaceColors[settingIndex]))
                    : Color.FromArgb(224, 224, 224));
                Button faceColorDefault = new Button { Text = "Default", Width = 80, Height = 30 };
                Action updateFaceColorText = delegate
                {
                    faceColorButton.Text = faceCustom ? "Choose color" : "Default colour";
                    faceColorDefault.Enabled = faceCustom;
                };
                updateFaceColorText();
                FlowLayoutPanel faceColorRow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    WrapContents = false,
                    FlowDirection = FlowDirection.LeftToRight,
                    Anchor = AnchorStyles.Right
                };
                faceColorRow.Controls.Add(faceColorButton);
                faceColorRow.Controls.Add(faceColorDefault);
                editorList.Add(faceColorRow);
                labelList.Add("Button colour");
                if (stateNames.Length > 0)
                {
                    editorList.Add(stateIconEditors);
                    labelList.Add("State-specific icons");
                }
                Panel artworkSize = null;
                Panel artworkOffsetX = null;
                Panel artworkOffsetY = null;
                Panel artworkCorner = null;
                ComboBox artworkStyle = null;
                Panel artworkDistance = null;
                Panel artworkBorderWidth = null;
                Panel artworkInsideWidth = null;
                Panel artworkInsideStrength = null;
                Button artworkBorderTop = null;
                Button artworkBorderBottom = null;
                Button artworkBorderMiddle = null;
                CheckBox artworkBorderMiddleOn = null;
                Panel playOffsetX = null;
                Panel playOffsetY = null;
                Panel pauseOffsetX = null;
                Panel pauseOffsetY = null;
                if (action == 1)
                {
                    playOffsetX = CreateSlider(_settings.PlayIconOffsetX, -30, 30, "px", 1);
                    playOffsetY = CreateSlider(_settings.PlayIconOffsetY, -30, 30, "px", 1);
                    pauseOffsetX = CreateSlider(_settings.PauseIconOffsetX, -30, 30, "px", 1);
                    pauseOffsetY = CreateSlider(_settings.PauseIconOffsetY, -30, 30, "px", 1);
                    editorList.AddRange(new Control[] { playOffsetX, playOffsetY, pauseOffsetX, pauseOffsetY });
                    labelList.AddRange(new[] { "Play icon horizontal centring", "Play icon vertical centring",
                        "Pause icon horizontal centring", "Pause icon vertical centring" });
                }
                if (action == 10)
                {
                    artworkSize = CreateSlider(_settings.ArtworkPopupSize, 200, 3000, "px", 50);
                    artworkOffsetX = CreateSlider(_settings.ArtworkPopupOffsetX, -1500, 1500, "px", 10);
                    artworkOffsetY = CreateSlider(_settings.ArtworkPopupOffsetY, -1000, 1000, "px", 10);
                    artworkCorner = CreateSlider(_settings.ArtworkPopupCorner, 0, 300, "px", 2);
                    artworkStyle = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Width = 220,
                        Items = { "Flat (standard)", "Neumorphic", "Neumorphic w/ inside" },
                        SelectedIndex = Math.Max(0, Math.Min(2, _settings.ArtworkPopupStyle))
                    };
                    artworkDistance = CreateSlider(_settings.ArtworkPopupNeumorphDistance, 2, 30, "px", 1);
                    artworkBorderWidth = CreateSlider(_settings.ArtworkPopupBorderWidth, 0, 80, "px", 1);
                    artworkInsideWidth = CreateSlider(_settings.ArtworkPopupInsideWidth, 2, 150, "px", 2);
                    artworkInsideStrength = CreateSlider(_settings.ArtworkPopupInsideStrength, 10, 100, "%", 5);
                    artworkBorderTop = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderTopArgb));
                    artworkBorderBottom = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderBottomArgb));
                    artworkBorderMiddleOn = CreateSettingCheckBox("Use", _settings.ArtworkPopupBorderMiddleEnabled);
                    artworkBorderMiddle = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderMiddleArgb));
                    editorList.AddRange(new Control[] { artworkSize, artworkOffsetX, artworkOffsetY, artworkCorner,
                        artworkStyle, artworkDistance, artworkInsideWidth, artworkInsideStrength, artworkBorderWidth,
                        artworkBorderTop, CreateMiddleRow(artworkBorderMiddleOn, artworkBorderMiddle), artworkBorderBottom });
                    labelList.AddRange(new[] { "Pop-up size (longest side)", "Pop-up horizontal offset",
                        "Pop-up vertical offset", "Pop-up corner radius", "Pop-up style", "Shadow distance",
                        "Inside shadow width", "Inside shadow strength", "Border width", "Border top color", "Border middle color", "Border bottom color" });
                }
                Control[] editors = editorList.ToArray();
                string[] labels = labelList.ToArray();
                layout.RowCount = editors.Length;
                layout.RowStyles.Clear();
                for (int i = 0; i < editors.Length; i++)
                {
                    int rowHeight = editors[i] == stateIconEditors ? Math.Max(42, stateNames.Length * 36) :
                        editors[i] == spacing ? 52 : 46;
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                    layout.Controls.Add(new Label
                    {
                        Text = labels[i],
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    layout.Controls.Add(editors[i], 1, i);
                }
                squareCornerRadius.Enabled = SliderValue(shape) == 0;
                ((TrackBar)shape.Tag).ValueChanged += delegate
                {
                    squareCornerRadius.Enabled = SliderValue(shape) == 0;
                };

                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                if (isCustom)
                {
                    Button remove = new Button { Text = "Remove this button", Width = 150, Dock = DockStyle.Left };
                    remove.Click += delegate
                    {
                        if (MessageBox.Show(dialog, "Remove this custom button?", "Custom button",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;
                        removeRequested = true;
                        dialog.DialogResult = DialogResult.OK;
                    };
                    footer.Controls.Add(remove);
                }
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);

                // ---- live preview: write the controls into the settings and repaint on every change
                Action previewApply = null;
                previewApply = delegate
                {
                    if (isCustom)
                    {
                        _settings.CustomButtonNames[customIndex] = customName.Text.Trim();
                        _settings.CustomButtonActionTypes[customIndex] = actionType.SelectedIndex;
                        _settings.CustomButtonActionValues[customIndex] = actionType.SelectedIndex == 1
                            ? shortcutBox.Text : string.Empty;
                    }
                    if (artworkSize != null)
                    {
                        _settings.ArtworkPopupSize = SliderValue(artworkSize);
                        _settings.ArtworkPopupOffsetX = SliderValue(artworkOffsetX);
                        _settings.ArtworkPopupOffsetY = SliderValue(artworkOffsetY);
                        _settings.ArtworkPopupCorner = SliderValue(artworkCorner);
                        _settings.ArtworkPopupStyle = Math.Max(0, artworkStyle.SelectedIndex);
                        _settings.ArtworkPopupNeumorphDistance = SliderValue(artworkDistance);
                        _settings.ArtworkPopupBorderWidth = SliderValue(artworkBorderWidth);
                        _settings.ArtworkPopupInsideWidth = SliderValue(artworkInsideWidth);
                        _settings.ArtworkPopupInsideStrength = SliderValue(artworkInsideStrength);
                        _settings.ArtworkPopupBorderTopArgb = ((Color)artworkBorderTop.Tag).ToArgb();
                        _settings.ArtworkPopupBorderBottomArgb = ((Color)artworkBorderBottom.Tag).ToArgb();
                        _settings.ArtworkPopupBorderMiddleEnabled = artworkBorderMiddleOn.Checked;
                        _settings.ArtworkPopupBorderMiddleArgb = ((Color)artworkBorderMiddle.Tag).ToArgb();
                    }
                    _settings.PlayerControlButtonVisible[action] = visible.Checked;
                    _settings.PlayerControlButtonSizes[settingIndex] = SliderValue(size);
                    _settings.PlayerControlCornerPercents[settingIndex] = SliderValue(shape);
                    _settings.PlayerControlSquareCornerRadii[settingIndex] = SliderValue(squareCornerRadius);
                    _settings.PlayerControlIconPercents[settingIndex] = SliderValue(icon);
                    _settings.PlayerControlIconOffsetX[settingIndex] = SliderValue(iconX);
                    _settings.PlayerControlIconOffsetY[settingIndex] = SliderValue(iconY);
                    _settings.PlayerControlElementSpacing[action] = SliderValue(spacing);
                    _settings.PlayerControlIconColorEnabled[settingIndex] = iconColorEnabled.Checked;
                    _settings.PlayerControlIconColors[settingIndex] = ((Color)iconColorButton.Tag).ToArgb();
                    for (int slot = 0; slot < onColorSlots.Length; slot++)
                        _settings.PlayerControlOnColors[onColorSlots[slot]] = ((Color)onColorButtons[slot].Tag).ToArgb();
                    _settings.PlayerControlFaceColors[settingIndex] = faceCustom ? ((Color)faceColorButton.Tag).ToArgb() : 0;
                    if (playOffsetX != null)
                    {
                        _settings.PlayIconOffsetX = SliderValue(playOffsetX);
                        _settings.PlayIconOffsetY = SliderValue(playOffsetY);
                        _settings.PauseIconOffsetX = SliderValue(pauseOffsetX);
                        _settings.PauseIconOffsetY = SliderValue(pauseOffsetY);
                    }
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                };
                foreach (Panel slider in new[] { size, shape, squareCornerRadius, icon, iconX, iconY, spacing,
                    artworkSize, artworkOffsetX, artworkOffsetY, artworkCorner, artworkDistance,
                    artworkInsideWidth, artworkInsideStrength, artworkBorderWidth,
                    playOffsetX, playOffsetY, pauseOffsetX, pauseOffsetY })
                    if (slider != null)
                        ((TrackBar)slider.Tag).ValueChanged += delegate { previewApply(); };
                visible.CheckedChanged += delegate { previewApply(); };
                iconColorEnabled.CheckedChanged += delegate { previewApply(); };
                iconColorButton.Click += delegate
                {
                    ChooseColor(iconColorButton);
                    previewApply();
                };
                faceColorButton.Click += delegate
                {
                    ChooseColor(faceColorButton);
                    faceCustom = true;
                    updateFaceColorText();
                    previewApply();
                };
                faceColorDefault.Click += delegate
                {
                    faceCustom = false;
                    updateFaceColorText();
                    previewApply();
                };
                foreach (Button onColorButton in onColorButtons)
                {
                    Button pickedOn = onColorButton;
                    pickedOn.Click += delegate
                    {
                        ChooseColor(pickedOn);
                        previewApply();
                    };
                }
                if (artworkStyle != null)
                {
                    artworkStyle.SelectedIndexChanged += delegate { previewApply(); };
                    artworkBorderMiddleOn.CheckedChanged += delegate { previewApply(); };
                    foreach (Button colorButton in new[] { artworkBorderTop, artworkBorderMiddle, artworkBorderBottom })
                    {
                        Button picked = colorButton;
                        picked.Click += delegate
                        {
                            ChooseColor(picked);
                            previewApply();
                        };
                    }
                }
                if (isCustom)
                {
                    customName.TextChanged += delegate { previewApply(); };
                    actionType.SelectedIndexChanged += delegate { previewApply(); };
                    shortcutBox.TextChanged += delegate { previewApply(); };
                }

                Control owner = _panels.Keys.FirstOrDefault();
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    // cancelled: put everything back the way it was when the dialog opened
                    CopySettings(snapshot, _settings);
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                    return;
                }

                if (isCustom && removeRequested)
                {
                    _settings.CustomButtonExists[customIndex] = false;
                    _settings.PlayerControlButtonVisible[action] = false;
                    _settings.CustomButtonActionTypes[customIndex] = 0;
                    _settings.CustomButtonActionValues[customIndex] = string.Empty;
                    _settings.CustomButtonNames[customIndex] = string.Empty;
                    _settings.PlayerControlCustomIcons[action] = string.Empty;
                    ApplyItemSettings("custom button");
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ReloadCustomButtonIcons();
                    return;
                }

                string customIcon = customIconPath.Text;
                customIcon = SaveCustomPlayerIcon(customIcon, action, -1, dialog);
                if (customIcon == null)
                    return;
                if (isCustom)
                {
                    _settings.CustomButtonNames[customIndex] = customName.Text.Trim();
                    _settings.CustomButtonActionTypes[customIndex] = actionType.SelectedIndex;
                    _settings.CustomButtonActionValues[customIndex] = actionType.SelectedIndex == 1
                        ? shortcutBox.Text
                        : string.Empty;
                }
                if (artworkSize != null)
                {
                    _settings.ArtworkPopupSize = SliderValue(artworkSize);
                    _settings.ArtworkPopupOffsetX = SliderValue(artworkOffsetX);
                    _settings.ArtworkPopupOffsetY = SliderValue(artworkOffsetY);
                    _settings.ArtworkPopupCorner = SliderValue(artworkCorner);
                    _settings.ArtworkPopupStyle = Math.Max(0, artworkStyle.SelectedIndex);
                    _settings.ArtworkPopupNeumorphDistance = SliderValue(artworkDistance);
                    _settings.ArtworkPopupBorderWidth = SliderValue(artworkBorderWidth);
                    _settings.ArtworkPopupInsideWidth = SliderValue(artworkInsideWidth);
                    _settings.ArtworkPopupInsideStrength = SliderValue(artworkInsideStrength);
                    _settings.ArtworkPopupBorderTopArgb = ((Color)artworkBorderTop.Tag).ToArgb();
                    _settings.ArtworkPopupBorderBottomArgb = ((Color)artworkBorderBottom.Tag).ToArgb();
                    _settings.ArtworkPopupBorderMiddleEnabled = artworkBorderMiddleOn.Checked;
                    _settings.ArtworkPopupBorderMiddleArgb = ((Color)artworkBorderMiddle.Tag).ToArgb();
                }
                _settings.PlayerControlButtonVisible[action] = visible.Checked;
                _settings.PlayerControlButtonSizes[settingIndex] = SliderValue(size);
                _settings.PlayerControlCornerPercents[settingIndex] = SliderValue(shape);
                _settings.PlayerControlSquareCornerRadii[settingIndex] = SliderValue(squareCornerRadius);
                _settings.PlayerControlIconPercents[settingIndex] = SliderValue(icon);
                _settings.PlayerControlIconOffsetX[settingIndex] = SliderValue(iconX);
                _settings.PlayerControlIconOffsetY[settingIndex] = SliderValue(iconY);
                _settings.PlayerControlElementSpacing[action] =
                    SliderValue(spacing);
                _settings.PlayerControlIconColorEnabled[settingIndex] = iconColorEnabled.Checked;
                _settings.PlayerControlIconColors[settingIndex] = ((Color)iconColorButton.Tag).ToArgb();
                _settings.PlayerControlCustomIcons[action] = customIcon;
                for (int slot = 0; slot < onColorSlots.Length; slot++)
                    _settings.PlayerControlOnColors[onColorSlots[slot]] = ((Color)onColorButtons[slot].Tag).ToArgb();
                _settings.PlayerControlFaceColors[settingIndex] = faceCustom ? ((Color)faceColorButton.Tag).ToArgb() : 0;
                for (int state = 0; state < stateIconPaths.Length; state++)
                {
                    string stateIcon = SaveCustomPlayerIcon(stateIconPaths[state].Text,
                        action, state + 1, dialog);
                    if (stateIcon == null)
                        return;
                    _settings.PlayerControlStateCustomIcons[action * 3 + state] = stateIcon;
                }
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                    {
                        panel.ReloadCustomButtonIcons();
                        panel.ApplySettings(_settings);
                    }
                if (!SaveSettings())
                    MessageBox.Show(dialog, "The button settings could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Keeps a tall dialog inside the screen: it shrinks to the work area and its rows scroll.</summary>
        /// <summary>Puts Save and Cancel at the right edge of the footer, vertically centred, at a fixed readable size.</summary>
        private static void LayoutDialogFooter(Panel footer, Button save, Button cancel)
        {
            save.Size = new Size(96, 34);
            cancel.Size = new Size(96, 34);
            footer.Controls.Add(save);
            footer.Controls.Add(cancel);
            Action place = delegate
            {
                int top = Math.Max(0, (footer.ClientSize.Height - save.Height) / 2);
                save.Location = new Point(Math.Max(0, footer.ClientSize.Width - save.Width - 16), top);
                cancel.Location = new Point(Math.Max(0, save.Left - cancel.Width - 8), top);
            };
            footer.Resize += delegate { place(); };
            place();
        }

        private static void FitDialogToScreen(Form dialog)
        {
            dialog.MinimumSize = Size.Empty;
            dialog.Load += delegate
            {
                Rectangle area = Screen.FromControl(dialog).WorkingArea;
                int maxHeight = (int)(area.Height * 0.92);
                if (dialog.Height > maxHeight)
                    dialog.Height = maxHeight;
                dialog.Top = area.Top + Math.Max(0, (area.Height - dialog.Height) / 2);
            };
            dialog.Shown += delegate
            {
                Rectangle area = Screen.FromControl(dialog).WorkingArea;
                int maxHeight = (int)(area.Height * 0.92);
                if (dialog.Height > maxHeight)
                    dialog.Height = maxHeight;
                if (dialog.Bottom > area.Bottom || dialog.Top < area.Top)
                    dialog.Top = area.Top + Math.Max(0, (area.Height - dialog.Height) / 2);
            };
        }

        /// <summary>Calls <paramref name="preview"/> whenever any value control inside <paramref name="root"/> changes.</summary>
        private static void HookLivePreview(Control root, Action preview)
        {
            TrackBar bar = root as TrackBar;
            if (bar != null)
                bar.ValueChanged += delegate { preview(); };
            CheckBox check = root as CheckBox;
            if (check != null)
                check.CheckedChanged += delegate { preview(); };
            ComboBox combo = root as ComboBox;
            if (combo != null)
                combo.SelectedIndexChanged += delegate { preview(); };
            TextBox text = root as TextBox;
            if (text != null)
                text.TextChanged += delegate { preview(); };
            Button button = root as Button;
            if (button != null && button.Tag is Color)
                button.Click += delegate { preview(); };   // added after the colour picker's own handler
            foreach (Control child in root.Controls)
                HookLivePreview(child, preview);
        }

        /// <summary>Repaints every panel with the current settings (no saving) - used by the live previews.</summary>
        private void ApplySettingsToPanels()
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed)
                    panel.ApplySettings(_settings);
        }

        /// <summary>Puts the settings back to a snapshot taken before a live-preview dialog opened.</summary>
        private void RestoreSettingsSnapshot(GradientTheaterSettings snapshot)
        {
            CopySettings(snapshot, _settings);
            ApplySettingsToPanels();
        }

        /// <summary>Small dialog with label / editor rows. Returns true when the user pressed Save.</summary>
        private bool ShowItemSettingsDialog(string title, KeyValuePair<string, Control>[] rows, Action preview = null)
        {
            int height = 110 + rows.Length * 46;
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(560, height),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2,
                RowCount = rows.Length
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < rows.Length; i++)
                {
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                    layout.Controls.Add(new Label
                    {
                        Text = rows[i].Key,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    Control editor = rows[i].Value;
                    if (editor is Panel && editor.Tag is TrackBar)
                        editor.Dock = DockStyle.Fill;
                    layout.Controls.Add(editor, 1, i);
                }
                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);
                if (preview != null)
                    foreach (KeyValuePair<string, Control> row in rows)
                        HookLivePreview(row.Value, preview);
                Control owner = _panels.Keys.FirstOrDefault();
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private void ApplyItemSettings(string what)
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed)
                    panel.ApplySettings(_settings);
            if (!SaveSettings())
                MessageBox.Show("The " + what + " settings could not be saved.",
                    "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowVolumeSettings()
        {
            CheckBox show = CreateSettingCheckBox("Show volume slider", _settings.ShowVolumeSlider);
            Panel width = CreateSlider(_settings.PlayerControlVolumeWidth, 60, 400, "px", 5);
            Panel thickness = CreateSlider(_settings.VolumeSliderThickness, 2, 24, "px", 1);
            Panel spacing = CreateSlider(_settings.PlayerControlElementSpacing[11], 0, 80, "px", 2);
            CheckBox neumorphic = CreateSettingCheckBox("Neumorphic (soft 3D groove and knob)", _settings.VolumeSliderNeumorphic);
            // neumorphic knob colour (Default = the automatic colour that matches the background)
            bool knobCustom = _settings.VolumeKnobColorArgb != 0;
            Button knobColor = CreateColorButton(knobCustom
                ? Color.FromArgb(255, Color.FromArgb(_settings.VolumeKnobColorArgb)) : Color.FromArgb(224, 224, 224));
            Button knobDefault = new Button { Text = "Default", Width = 80, Height = 30 };
            Action updateKnobText = delegate
            {
                knobColor.Text = knobCustom ? "Choose color" : "Default colour";
                knobDefault.Enabled = knobCustom;
            };
            updateKnobText();
            FlowLayoutPanel knobRow = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.Right
            };
            knobRow.Controls.Add(knobColor);
            knobRow.Controls.Add(knobDefault);
            GradientTheaterSettings snapshot = _settings.Copy();
            Action preview = delegate
            {
                _settings.VolumeKnobColorArgb = knobCustom ? ((Color)knobColor.Tag).ToArgb() : 0;
                _settings.ShowVolumeSlider = show.Checked;
                _settings.VolumeSliderNeumorphic = neumorphic.Checked;
                _settings.PlayerControlVolumeWidth = SliderValue(width);
                _settings.VolumeSliderThickness = SliderValue(thickness);
                _settings.PlayerControlElementSpacing[11] = SliderValue(spacing);
                ApplySettingsToPanels();
            };
            knobColor.Click += delegate
            {
                ChooseColor(knobColor);
                knobCustom = true;
                updateKnobText();
                preview();
            };
            knobDefault.Click += delegate
            {
                knobCustom = false;
                updateKnobText();
                preview();
            };
            if (!ShowItemSettingsDialog("Volume settings", new[] {
                new KeyValuePair<string, Control>("Show volume slider", show),
                new KeyValuePair<string, Control>("Slider style", neumorphic),
                new KeyValuePair<string, Control>("Knob colour (neumorphic)", knobRow),
                new KeyValuePair<string, Control>("Volume slider width", width),
                new KeyValuePair<string, Control>("Volume bar thickness", thickness),
                new KeyValuePair<string, Control>("Volume spacing (px)", spacing) }, preview))
            {
                RestoreSettingsSnapshot(snapshot);
                return;
            }
            _settings.ShowVolumeSlider = show.Checked;
            _settings.VolumeSliderNeumorphic = neumorphic.Checked;
            _settings.VolumeKnobColorArgb = knobCustom ? ((Color)knobColor.Tag).ToArgb() : 0;
            _settings.PlayerControlVolumeWidth = SliderValue(width);
            _settings.VolumeSliderThickness = SliderValue(thickness);
            _settings.PlayerControlElementSpacing[11] = SliderValue(spacing);
            ApplyItemSettings("volume");
        }

        private void ShowRatingSettings()
        {
            CheckBox show = CreateSettingCheckBox("Show interactive rating", _settings.ShowRating);
            Panel spacing = CreateSlider(_settings.PlayerControlElementSpacing[12], 0, 80, "px", 2);
            Panel starSize = CreateSlider(_settings.RatingStarSize, 8, 100, "px", 1);
            CheckBox ratingMini = CreateSettingCheckBox("Inside the progress bar's mini display (above the bar, left)", _settings.RatingMiniDisplay);
            Button filled = CreateColorButton(Color.FromArgb(_settings.RatingFilledArgb));
            Button empty = CreateColorButton(Color.FromArgb(_settings.RatingEmptyArgb));
            filled.Click += delegate { ChooseColor(filled); };
            empty.Click += delegate { ChooseColor(empty); };
            GradientTheaterSettings snapshot = _settings.Copy();
            Action preview = delegate
            {
                _settings.ShowRating = show.Checked;
                _settings.PlayerControlElementSpacing[12] = SliderValue(spacing);
                _settings.RatingStarSize = SliderValue(starSize);
                _settings.RatingMiniDisplay = ratingMini.Checked;
                _settings.RatingFilledArgb = ((Color)filled.Tag).ToArgb();
                _settings.RatingEmptyArgb = ((Color)empty.Tag).ToArgb();
                ApplySettingsToPanels();
            };
            if (!ShowItemSettingsDialog("Rating settings", new[] {
                new KeyValuePair<string, Control>("Show rating", show),
                new KeyValuePair<string, Control>("Rating spacing (px)", spacing),
                new KeyValuePair<string, Control>("Rating star size", starSize),
                new KeyValuePair<string, Control>("Rating position", ratingMini),
                new KeyValuePair<string, Control>("Rated star color", filled),
                new KeyValuePair<string, Control>("Unrated star color", empty) }, preview))
            {
                RestoreSettingsSnapshot(snapshot);
                return;
            }
            _settings.ShowRating = show.Checked;
            _settings.PlayerControlElementSpacing[12] = SliderValue(spacing);
            _settings.RatingStarSize = SliderValue(starSize);
            _settings.RatingMiniDisplay = ratingMini.Checked;
            _settings.RatingFilledArgb = ((Color)filled.Tag).ToArgb();
            _settings.RatingEmptyArgb = ((Color)empty.Tag).ToArgb();
            ApplyItemSettings("rating");
        }

        private void ShowProgressBarSettings()
        {
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = "Progress bar settings",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(620, 1064),
                MinimumSize = new Size(620, 1064),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                CheckBox visible = CreateSettingCheckBox("Visible", _settings.ShowPlaybackProgress);
                Panel length = CreateSlider(_settings.ProgressBarWidth, 60, 1200, "px", 10);
                Panel thickness = CreateSlider(_settings.ProgressBarThickness, 2, 24, "px", 1);
                Panel timeSize = CreateSlider(_settings.PlaybackTimeFontSize, 8, 32, "px", 1);
                ComboBox timePosition = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                timePosition.Items.AddRange(new object[] { "Left and right of the bar", "Above the bar (at its ends)" });
                timePosition.SelectedIndex = _settings.ProgressBarTimesAbove ? 1 : 0;
                Panel timeGap = CreateSlider(_settings.ProgressBarTimeGap, -20, 80, "px", 1);
                Panel spacing = CreateSpacingSelector(_settings.PlayerControlElementSpacing[13]);
                CheckBox showTags = CreateSettingCheckBox(
                    "Show track tags above the bar", _settings.ProgressBarShowTags);
                ComboBox tagPreset = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                tagPreset.Items.AddRange(new object[] { "Same as Track info display", "Artist - Title", "Title",
                    "Artist", "Album", "Artist - Album - Title" });
                tagPreset.SelectedIndex = Math.Max(0, Math.Min(5, _settings.ProgressBarTagPreset));
                Panel tagSize = CreateSlider(_settings.ProgressBarTagFontSize, 8, 48, "px", 1);
                Panel tagGap = CreateSlider(_settings.ProgressBarTagGap, -40, 40, "px", 1);
                Button tagColor = CreateColorButton(Color.FromArgb(_settings.ProgressBarTagColorArgb));
                tagColor.Click += delegate { ChooseColor(tagColor); };
                Panel tagInsetLeft = CreateSlider(_settings.ProgressBarTagInsetLeft, 0, 600, "px", 10);
                Panel tagInsetRight = CreateSlider(_settings.ProgressBarTagInsetRight, 0, 600, "px", 10);
                CheckBox progressNeumorphic = CreateSettingCheckBox("Neumorphic (soft 3D groove and knob)", _settings.ProgressBarNeumorphic);
                CheckBox miniDisplay = CreateSettingCheckBox("Frame like the main display (mini display)", _settings.ProgressBarMiniDisplay);
                Panel miniPadding = CreateSlider(_settings.ProgressBarMiniPadding, 0, 80, "px", 2);
                Panel progressOffsetY = CreateSlider(_settings.PlayerControlElementOffsetY[13], -150, 150, "px", 5);
                Panel tagOffsetY = CreateSlider(_settings.ProgressBarTagOffsetY, -150, 150, "px", 1);
                Control[] editors = { visible, length, thickness, timeSize, timePosition, timeGap, spacing,
                    showTags, tagPreset, tagSize, tagGap, tagColor, tagInsetLeft, tagInsetRight, progressNeumorphic,
                    miniDisplay, miniPadding, progressOffsetY, tagOffsetY };
                string[] labels = { "Show the progress bar", "Bar length", "Bar thickness",
                    "Time display size", "Time position", "Gap between time and bar", "Spacing after this item (px)",
                    "Tags above the bar", "Tags shown", "Tag text size", "Gap between tags and bar", "Tag text color",
                    "Tag text: space from the left end", "Tag text: space from the right end", "Bar style",
                    "Mini display", "Mini display padding",
                    "Vertical offset (bar, times and tags)", "Tag text vertical offset" };
                layout.RowCount = editors.Length;
                for (int i = 0; i < editors.Length; i++)
                {
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, editors[i] == spacing ? 52 : 46));
                    layout.Controls.Add(new Label
                    {
                        Text = labels[i],
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    layout.Controls.Add(editors[i], 1, i);
                }

                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);

                // live preview: apply every change right away; Cancel restores the snapshot
                GradientTheaterSettings snapshot = _settings.Copy();
                Action preview = delegate
                {
                    _settings.ShowPlaybackProgress = visible.Checked;
                    _settings.ProgressBarWidth = SliderValue(length);
                    _settings.ProgressBarThickness = SliderValue(thickness);
                    _settings.PlaybackTimeFontSize = SliderValue(timeSize);
                    _settings.ProgressBarTimesAbove = timePosition.SelectedIndex == 1;
                    _settings.ProgressBarTimeGap = SliderValue(timeGap);
                    _settings.PlayerControlElementSpacing[13] = SliderValue(spacing);
                    _settings.ProgressBarShowTags = showTags.Checked;
                    _settings.ProgressBarTagPreset = tagPreset.SelectedIndex;
                    _settings.ProgressBarTagFontSize = SliderValue(tagSize);
                    _settings.ProgressBarTagGap = SliderValue(tagGap);
                    _settings.ProgressBarTagColorArgb = ((Color)tagColor.Tag).ToArgb();
                    _settings.ProgressBarTagInsetLeft = SliderValue(tagInsetLeft);
                    _settings.ProgressBarTagInsetRight = SliderValue(tagInsetRight);
                    _settings.ProgressBarNeumorphic = progressNeumorphic.Checked;
                    _settings.ProgressBarMiniDisplay = miniDisplay.Checked;
                    _settings.ProgressBarMiniPadding = SliderValue(miniPadding);
                    _settings.PlayerControlElementOffsetY[13] = SliderValue(progressOffsetY);
                    _settings.ProgressBarTagOffsetY = SliderValue(tagOffsetY);
                    ApplySettingsToPanels();
                };
                foreach (Control editor in editors)
                    HookLivePreview(editor, preview);

                Control owner = _panels.Keys.FirstOrDefault();
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    RestoreSettingsSnapshot(snapshot);
                    return;
                }

                _settings.ShowPlaybackProgress = visible.Checked;
                _settings.ProgressBarWidth = SliderValue(length);
                _settings.ProgressBarThickness = SliderValue(thickness);
                _settings.PlaybackTimeFontSize = SliderValue(timeSize);
                    _settings.ProgressBarTimesAbove = timePosition.SelectedIndex == 1;
                    _settings.ProgressBarTimeGap = SliderValue(timeGap);
                _settings.PlayerControlElementSpacing[13] = SliderValue(spacing);
                _settings.ProgressBarShowTags = showTags.Checked;
                _settings.ProgressBarTagPreset = tagPreset.SelectedIndex;
                _settings.ProgressBarTagFontSize = SliderValue(tagSize);
                _settings.ProgressBarTagGap = SliderValue(tagGap);
                _settings.ProgressBarTagColorArgb = ((Color)tagColor.Tag).ToArgb();
                _settings.ProgressBarTagInsetLeft = SliderValue(tagInsetLeft);
                _settings.ProgressBarTagInsetRight = SliderValue(tagInsetRight);
                _settings.ProgressBarNeumorphic = progressNeumorphic.Checked;
                    _settings.ProgressBarMiniDisplay = miniDisplay.Checked;
                    _settings.ProgressBarMiniPadding = SliderValue(miniPadding);
                _settings.PlayerControlElementOffsetY[13] = SliderValue(progressOffsetY);
                _settings.ProgressBarTagOffsetY = SliderValue(tagOffsetY);
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                        panel.ApplySettings(_settings);
                if (!SaveSettings())
                    MessageBox.Show(dialog, "The progress bar settings could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FlowLayoutPanel CreatePlayerLayoutEditor()
        {
            FlowLayoutPanel layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Height = 230,
                Padding = new Padding(2),
                Margin = Padding.Empty
            };
            PopulatePlayerLayoutEditor(layout);
            layout.SizeChanged += delegate { FitLayoutEditorHeight(layout); };
            layout.ParentChanged += delegate { FitLayoutEditorHeight(layout); };
            return layout;
        }

        /// <summary>Sizes the layout editor card to its wrapped buttons, so no empty space is left below them.</summary>
        private static void FitLayoutEditorHeight(FlowLayoutPanel layout)
        {
            if (layout == null || layout.IsDisposed || layout.Width < 100)
                return;
            TableLayoutPanel table = layout.Parent as TableLayoutPanel;
            Panel card = table != null ? table.Parent as Panel : null;
            if (table == null || card == null)
                return;
            int needed = Math.Max(60, layout.GetPreferredSize(new Size(layout.Width, 0)).Height + 8);
            int row = table.GetRow(layout);
            if (row < 0 || row >= table.RowStyles.Count || Math.Abs(table.RowStyles[row].Height - needed) < 2f)
                return;
            table.RowStyles[row].Height = needed;
            card.Height = 62 + needed;
            FlowLayoutPanel column = card.Parent as FlowLayoutPanel;
            if (column != null)
                ResizeSettingsColumn(column);
        }

        /// <summary>(Re)builds the draggable item buttons of the player bar layout editor.</summary>
        private void PopulatePlayerLayoutEditor(FlowLayoutPanel layout)
        {
            foreach (Control old in layout.Controls.Cast<Control>().ToList())
            {
                layout.Controls.Remove(old);
                old.Dispose();
            }
            Button dragged = null;
            Point dragStart = Point.Empty;
            foreach (int element in _settings.PlayerControlElementOrder)
            {
                if (!IsEditorElement(element) ||
                    (IsCustomButtonElement(element) && !_settings.CustomButtonExists[element - 14]) ||
                    (IsSpacerElement(element) && !_settings.SpacerExists[element - 24]))
                    continue;
                Button item = new Button
                {
                    Text = LayoutElementLabel(element) + "...",
                    Tag = element,
                    Width = Math.Max(96, Math.Min(142, TextRenderer.MeasureText(
                        LayoutElementLabel(element) + "...", SystemFonts.DefaultFont).Width + 24)),
                    Height = 34,
                    Margin = new Padding(2, 2, 6, 2),
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    AllowDrop = true,
                    Cursor = Cursors.Hand
                };
                UpdatePlayerLayoutItem(item);
                item.Click += delegate
                {
                    if (IsSpacerElement((int)item.Tag))
                    {
                        ShowSpacerSettings((int)item.Tag - 24);
                        PopulatePlayerLayoutEditor(layout);
                    }
                    else if (IsCustomButtonElement((int)item.Tag))
                    {
                        ShowPlayerButtonSettings((int)item.Tag);
                        PopulatePlayerLayoutEditor(layout);
                    }
                    else if (IsIntegratedToolbarElement((int)item.Tag))
                    {
                        ShowIntegratedToolbarSettings((int)item.Tag - 34);
                        PopulatePlayerLayoutEditor(layout);
                    }
                    else if ((int)item.Tag < 11)
                    {
                        ShowPlayerButtonSettings((int)item.Tag);
                        UpdatePlayerLayoutItem(item);
                    }
                    else if ((int)item.Tag == 13)
                    {
                        ShowProgressBarSettings();
                        UpdatePlayerLayoutItem(item);
                    }
                    else if ((int)item.Tag == 11)
                    {
                        ShowVolumeSettings();
                        UpdatePlayerLayoutItem(item);
                    }
                    else if ((int)item.Tag == 12)
                    {
                        ShowRatingSettings();
                        UpdatePlayerLayoutItem(item);
                    }
                };
                item.MouseDown += delegate(object sender, MouseEventArgs e)
                {
                    if (e.Button != MouseButtons.Left)
                        return;
                    dragged = (Button)sender;
                    dragStart = e.Location;
                };
                item.MouseMove += delegate(object sender, MouseEventArgs e)
                {
                    if (dragged != item || e.Button != MouseButtons.Left)
                        return;
                    Size dragSize = SystemInformation.DragSize;
                    Rectangle dragBounds = new Rectangle(
                        dragStart.X - dragSize.Width / 2,
                        dragStart.Y - dragSize.Height / 2,
                        dragSize.Width,
                        dragSize.Height);
                    if (dragBounds.Contains(e.Location))
                        return;
                    item.DoDragDrop(item, DragDropEffects.Move);
                    dragged = null;
                };
                item.MouseUp += delegate
                {
                    if (dragged == item)
                        dragged = null;
                };
                item.DragOver += delegate(object sender, DragEventArgs e)
                {
                    if (dragged != null && dragged != sender)
                        e.Effect = DragDropEffects.Move;
                };
                item.DragDrop += delegate(object sender, DragEventArgs e)
                {
                    Button target = (Button)sender;
                    if (dragged == null || dragged == target)
                        return;
                    layout.Controls.SetChildIndex(dragged, layout.Controls.GetChildIndex(target));
                    // shown items in their new order, then the items that are not shown (retired / not added yet)
                    int[] shown = layout.Controls.Cast<Button>().Where(button => (int)button.Tag >= 0)
                        .Select(button => (int)button.Tag).ToArray();
                    _settings.PlayerControlElementOrder = shown
                        .Concat(_settings.PlayerControlElementOrder.Where(id => !shown.Contains(id))).ToArray();
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                    if (!SaveSettings())
                        MessageBox.Show(layout.FindForm(), "The player bar order could not be saved.",
                            "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
                layout.Controls.Add(item);
            }
            Button addCustom = new Button
            {
                Text = "+ Add custom button",
                Tag = -1,
                Width = 150,
                Height = 34,
                Margin = new Padding(2, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Enabled = _settings.CustomButtonExists.Any(exists => !exists)
            };
            addCustom.Click += delegate
            {
                int free = Array.IndexOf(_settings.CustomButtonExists, false);
                if (free < 0)
                    return;
                _settings.CustomButtonExists[free] = true;
                _settings.PlayerControlButtonVisible[14 + free] = true;
                ShowPlayerButtonSettings(14 + free);
                PopulatePlayerLayoutEditor(layout);
            };
            layout.Controls.Add(addCustom);
            Button addSpace = new Button
            {
                Text = "+ Add space",
                Tag = -1,
                Width = 120,
                Height = 34,
                Margin = new Padding(2, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = Color.FromArgb(255, 224, 150),
                Cursor = Cursors.Hand,
                Enabled = _settings.SpacerExists.Any(exists => !exists)
            };
            addSpace.Click += delegate
            {
                int free = Array.IndexOf(_settings.SpacerExists, false);
                if (free < 0)
                    return;
                _settings.SpacerExists[free] = true;
                _settings.SpacerWidths[free] = 20;
                ShowSpacerSettings(free);
                PopulatePlayerLayoutEditor(layout);
            };
            layout.Controls.Add(addSpace);
            FitLayoutEditorHeight(layout);
        }

        private void ShowSpacerSettings(int spacer)
        {
            Panel width = CreateSlider(_settings.SpacerWidths[spacer], 0, 300, "px", 5);
            Panel after = CreateSlider(_settings.PlayerControlElementSpacing[24 + spacer], 0, 80, "px", 2);
            CheckBox remove = CreateSettingCheckBox("Remove this space", false);
            GradientTheaterSettings snapshot = _settings.Copy();
            Action preview = delegate
            {
                _settings.SpacerWidths[spacer] = SliderValue(width);
                _settings.PlayerControlElementSpacing[24 + spacer] = SliderValue(after);
                ApplySettingsToPanels();
            };
            if (!ShowItemSettingsDialog("Space settings", new[] {
                new KeyValuePair<string, Control>("Space width", width),
                new KeyValuePair<string, Control>("Spacing after this item (px)", after),
                new KeyValuePair<string, Control>("Remove", remove) }, preview))
            {
                // cancelled: undo the preview; a space that was just added keeps its default width
                RestoreSettingsSnapshot(snapshot);
                ApplyItemSettings("space");
                return;
            }
            if (remove.Checked)
                _settings.SpacerExists[spacer] = false;
            else
            {
                _settings.SpacerWidths[spacer] = SliderValue(width);
                _settings.PlayerControlElementSpacing[24 + spacer] = SliderValue(after);
            }
            ApplyItemSettings("space");
        }

        private void ShowIntegratedToolbarSettings(int toolbarIndex)
        {
            if (toolbarIndex < 0 || toolbarIndex >= _settings.IntegratedToolbarVisible.Length)
                return;
            int element = 34 + toolbarIndex;
            GradientTheaterSettings snapshot = _settings.Copy();
            CheckBox visible = CreateSettingCheckBox("Visible", _settings.IntegratedToolbarVisible[toolbarIndex]);
            Panel width = CreateSlider(_settings.IntegratedToolbarWidths[toolbarIndex], 80, 360, "px", 5);
            Panel height = CreateSlider(_settings.IntegratedToolbarHeights[toolbarIndex], 32, 100, "px", 2);
            Panel corner = CreateSlider(_settings.IntegratedToolbarCornerRadius, 0, 40, "px", 1);
            ComboBox style = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                Items = { "Follow player controls", "Flat", "Neumorphic", "Neumorphic (inset when active)", "Icons only" },
                SelectedIndex = Math.Max(0, Math.Min(4, _settings.IntegratedToolbarStyle + 1))
            };
            Panel shadowDistance = CreateSlider(_settings.IntegratedToolbarNeumorphDistance, 2, 24, "px", 1);
            Panel shadowStrength = CreateSlider(_settings.IntegratedToolbarNeumorphStrength, 10, 100, "%", 5);
            Panel pedestalHorizontalGap = CreateSlider(
                _settings.IntegratedToolbarPedestalHorizontalGap[toolbarIndex], 0, 30, "px", 1);
            Panel pedestalVerticalGap = CreateSlider(
                _settings.IntegratedToolbarPedestalVerticalGap[toolbarIndex], 0, 30, "px", 1);
            Panel pedestalCornerRadius = CreateSlider(
                _settings.IntegratedToolbarPedestalCornerRadius[toolbarIndex], 0, 60, "px", 1);
            Button pedestalColor = CreateColorButton(
                Color.FromArgb(_settings.IntegratedToolbarPedestalColorArgb[toolbarIndex]));
            pedestalColor.Click += delegate { ChooseColor(pedestalColor); };
            Panel spacing = CreateSlider(_settings.PlayerControlElementSpacing[element], 0, 80, "px", 2);
            Panel offsetX = CreateSlider(_settings.PlayerControlElementOffsetX[element], -300, 300, "px", 5);
            Panel offsetY = CreateSlider(_settings.PlayerControlElementOffsetY[element], -150, 150, "px", 5);
            string title = toolbarIndex == 0 ? "Output Device + Equaliser settings" : "Loudness settings";
            Panel eqIconSize = CreateSlider(_settings.IntegratedEqIconSize, 20, 80, "%", 2);
            Panel eqIconX = CreateSlider(_settings.IntegratedEqIconOffsetX, -50, 50, "px", 1);
            Panel eqIconY = CreateSlider(_settings.IntegratedEqIconOffsetY, -50, 50, "px", 1);
            Button eqIconColor = CreateColorButton(Color.FromArgb(_settings.IntegratedEqIconColorArgb));
            Button eqActiveColor = CreateColorButton(Color.FromArgb(_settings.IntegratedEqActiveColorArgb));
            Panel outputButtonWidth = CreateSlider(
                _settings.IntegratedOutputButtonWidthPercent, 10, 90, "%", 2);
            Panel outputIconStretchHorizontal = CreateSlider(
                _settings.IntegratedOutputIconStretchHorizontal, 25, 200, "%", 5);
            Panel outputIconStretchVertical = CreateSlider(
                _settings.IntegratedOutputIconStretchVertical, 25, 200, "%", 5);
            eqIconColor.Click += delegate { ChooseColor(eqIconColor); };
            eqActiveColor.Click += delegate { ChooseColor(eqActiveColor); };
            Panel outputPresetGap = CreateSlider(_settings.IntegratedOutputPresetGap, 0, 30, "px", 1);
            Panel presetsIconWidth = CreateSlider(_settings.IntegratedPresetsIconWidth, 10, 100, "%", 2);
            Panel presetsIconHeight = CreateSlider(_settings.IntegratedPresetsIconHeight, 10, 100, "%", 2);
            Button presetsIconColor = CreateColorButton(Color.FromArgb(_settings.IntegratedPresetsIconColorArgb));
            presetsIconColor.Click += delegate { ChooseColor(presetsIconColor); };
            Panel loudnessToggleTextSize = CreateSlider(_settings.IntegratedLoudnessToggleTextSize, 6, 32, "px", 1);
            Panel loudnessModeTextSize = CreateSlider(_settings.IntegratedLoudnessModeTextSize, 6, 32, "px", 1);
            Button loudnessTextColor = CreateColorButton(Color.FromArgb(_settings.IntegratedLoudnessTextColorArgb));
            loudnessTextColor.Click += delegate { ChooseColor(loudnessTextColor); };
            Button idleButtonColor = CreateColorButton(Color.FromArgb(_settings.IntegratedToolbarIdleColorArgb));
            idleButtonColor.Click += delegate { ChooseColor(idleButtonColor); };
            Button[] loudnessActiveColors = new Button[5];
            string[] loudnessActiveColorLabels =
                { "ON button pressed colour", "Omega button pressed colour", "Bass button pressed colour",
                  "Mid button pressed colour", "Treble button pressed colour" };
            for (int i = 0; i < loudnessActiveColors.Length; i++)
            {
                int colorIndex = i + 1;
                Button colorButton = loudnessActiveColors[i] =
                    CreateColorButton(Color.FromArgb(_settings.IntegratedLoudnessActiveColors[colorIndex]));
                colorButton.Click += delegate { ChooseColor(colorButton); };
            }
            Panel loudnessHorizontalGap =
                CreateSlider(_settings.IntegratedLoudnessHorizontalGap, 0, 30, "px", 1);
            Panel loudnessVerticalGap =
                CreateSlider(_settings.IntegratedLoudnessVerticalGap, 0, 30, "px", 1);
            TextBox[] loudnessLabels = new TextBox[6];
            string[] loudnessLabelNames = { "OFF label", "ON label", "Omega label", "Bass label", "Mid label", "Treble label" };
            for (int i = 0; i < loudnessLabels.Length; i++)
                loudnessLabels[i] = new TextBox { Text = _settings.IntegratedLoudnessLabels[i], Width = 180 };

            Action preview = delegate
            {
                _settings.IntegratedToolbarVisible[toolbarIndex] = visible.Checked;
                _settings.IntegratedToolbarWidths[toolbarIndex] = SliderValue(width);
                _settings.IntegratedToolbarHeights[toolbarIndex] = SliderValue(height);
                _settings.IntegratedToolbarCornerRadius = SliderValue(corner);
                _settings.IntegratedToolbarStyle = style.SelectedIndex - 1;
                _settings.IntegratedToolbarNeumorphDistance = SliderValue(shadowDistance);
                _settings.IntegratedToolbarNeumorphStrength = SliderValue(shadowStrength);
                _settings.IntegratedToolbarPedestalHorizontalGap[toolbarIndex] =
                    SliderValue(pedestalHorizontalGap);
                _settings.IntegratedToolbarPedestalVerticalGap[toolbarIndex] =
                    SliderValue(pedestalVerticalGap);
                _settings.IntegratedToolbarPedestalCornerRadius[toolbarIndex] =
                    SliderValue(pedestalCornerRadius);
                _settings.IntegratedToolbarPedestalColorArgb[toolbarIndex] =
                    ((Color)pedestalColor.Tag).ToArgb();
                _settings.IntegratedToolbarIdleColorArgb = ((Color)idleButtonColor.Tag).ToArgb();
                _settings.PlayerControlElementSpacing[element] = SliderValue(spacing);
                _settings.PlayerControlElementOffsetX[element] = SliderValue(offsetX);
                _settings.PlayerControlElementOffsetY[element] = SliderValue(offsetY);
                if (toolbarIndex == 0)
                {
                    _settings.IntegratedOutputPresetGap = SliderValue(outputPresetGap);
                    _settings.IntegratedOutputButtonWidthPercent = SliderValue(outputButtonWidth);
                    _settings.IntegratedOutputIconStretchHorizontal =
                        SliderValue(outputIconStretchHorizontal);
                    _settings.IntegratedOutputIconStretchVertical =
                        SliderValue(outputIconStretchVertical);
                }
                _settings.IntegratedEqIconSize = SliderValue(eqIconSize);
                _settings.IntegratedEqIconOffsetX = SliderValue(eqIconX);
                _settings.IntegratedEqIconOffsetY = SliderValue(eqIconY);
                _settings.IntegratedEqIconColorArgb = ((Color)eqIconColor.Tag).ToArgb();
                _settings.IntegratedEqActiveColorArgb = ((Color)eqActiveColor.Tag).ToArgb();
                _settings.IntegratedPresetsIconWidth = SliderValue(presetsIconWidth);
                _settings.IntegratedPresetsIconHeight = SliderValue(presetsIconHeight);
                _settings.IntegratedPresetsIconColorArgb = ((Color)presetsIconColor.Tag).ToArgb();
                _settings.IntegratedLoudnessToggleTextSize = SliderValue(loudnessToggleTextSize);
                _settings.IntegratedLoudnessModeTextSize = SliderValue(loudnessModeTextSize);
                _settings.IntegratedLoudnessTextColorArgb = ((Color)loudnessTextColor.Tag).ToArgb();
                for (int i = 0; i < loudnessActiveColors.Length; i++)
                    _settings.IntegratedLoudnessActiveColors[i + 1] =
                        ((Color)loudnessActiveColors[i].Tag).ToArgb();
                if (toolbarIndex == 1)
                {
                    _settings.IntegratedLoudnessHorizontalGap = SliderValue(loudnessHorizontalGap);
                    _settings.IntegratedLoudnessVerticalGap = SliderValue(loudnessVerticalGap);
                }
                for (int i = 0; i < loudnessLabels.Length; i++)
                    _settings.IntegratedLoudnessLabels[i] = loudnessLabels[i].Text;
                ApplySettingsToPanels();
            };

            List<KeyValuePair<string, Control>> rows = new List<KeyValuePair<string, Control>>
            {
                new KeyValuePair<string, Control>("Show in player bar", visible),
                new KeyValuePair<string, Control>("Box width", width),
                new KeyValuePair<string, Control>("Box height", height),
                new KeyValuePair<string, Control>("Corner radius", corner),
                new KeyValuePair<string, Control>("Button style", style),
                new KeyValuePair<string, Control>("Shadow distance", shadowDistance),
                new KeyValuePair<string, Control>("Shadow strength", shadowStrength),
                new KeyValuePair<string, Control>("Group pedestal horizontal gap", pedestalHorizontalGap),
                new KeyValuePair<string, Control>("Group pedestal vertical gap", pedestalVerticalGap),
                new KeyValuePair<string, Control>("Group pedestal corner radius", pedestalCornerRadius),
                new KeyValuePair<string, Control>("Group pedestal colour", pedestalColor),
                new KeyValuePair<string, Control>("Idle button colour", idleButtonColor),
                new KeyValuePair<string, Control>("Spacing after item", spacing),
                new KeyValuePair<string, Control>("Horizontal offset", offsetX),
                new KeyValuePair<string, Control>("Vertical offset", offsetY)
            };
            if (toolbarIndex == 0)
            {
                rows.Add(new KeyValuePair<string, Control>(
                    "Output Device button width (Preset fills remainder)", outputButtonWidth));
                rows.Add(new KeyValuePair<string, Control>(
                    "Output Device icon stretch horizontally", outputIconStretchHorizontal));
                rows.Add(new KeyValuePair<string, Control>(
                    "Output Device icon stretch vertically", outputIconStretchVertical));
                rows.Add(new KeyValuePair<string, Control>("Output icon scale", eqIconSize));
                rows.Add(new KeyValuePair<string, Control>("Output icon horizontal position", eqIconX));
                rows.Add(new KeyValuePair<string, Control>("Output icon vertical position", eqIconY));
                rows.Add(new KeyValuePair<string, Control>("Output icon colour", eqIconColor));
                rows.Add(new KeyValuePair<string, Control>("Output/preset button gap", outputPresetGap));
                rows.Add(new KeyValuePair<string, Control>("Preset icon horizontal stretch", presetsIconWidth));
                rows.Add(new KeyValuePair<string, Control>("Preset icon vertical stretch", presetsIconHeight));
                rows.Add(new KeyValuePair<string, Control>("Preset icon colour", presetsIconColor));
            }
            else
            {
                rows.Add(new KeyValuePair<string, Control>("ON/OFF text size", loudnessToggleTextSize));
                rows.Add(new KeyValuePair<string, Control>("Mode text size", loudnessModeTextSize));
                rows.Add(new KeyValuePair<string, Control>("Text colour", loudnessTextColor));
                rows.Add(new KeyValuePair<string, Control>("Horizontal gap between buttons", loudnessHorizontalGap));
                rows.Add(new KeyValuePair<string, Control>("Vertical gap between buttons", loudnessVerticalGap));
                for (int i = 0; i < loudnessActiveColors.Length; i++)
                    rows.Add(new KeyValuePair<string, Control>(loudnessActiveColorLabels[i], loudnessActiveColors[i]));
                for (int i = 0; i < loudnessLabels.Length; i++)
                    rows.Add(new KeyValuePair<string, Control>(loudnessLabelNames[i], loudnessLabels[i]));
            }

            if (!ShowItemSettingsDialog(title, rows.ToArray(), preview))
            {
                RestoreSettingsSnapshot(snapshot);
                return;
            }

            preview();
            ApplyItemSettings(title);
        }

        private void UpdatePlayerLayoutEditor(FlowLayoutPanel layout)
        {
            if (layout == null || layout.IsDisposed)
                return;
            foreach (Button item in layout.Controls.OfType<Button>())
                if ((int)item.Tag >= 0)
                    UpdatePlayerLayoutItem(item);
        }

        private void UpdatePlayerLayoutItem(Button item)
        {
            int element = (int)item.Tag;
            if (IsSpacerElement(element))
            {
                item.BackColor = Color.FromArgb(255, 224, 150);
                item.ForeColor = Color.FromArgb(70, 50, 0);
                return;
            }
            bool visible = IsIntegratedToolbarElement(element)
                ? _settings.IntegratedToolbarVisible[element - 34]
                : element < 11 || IsCustomButtonElement(element)
                ? _settings.PlayerControlButtonVisible[element]
                : element == 11 ? _settings.ShowVolumeSlider :
                element == 12 ? _settings.ShowRating :
                element == 13 && _settings.ShowPlaybackProgress;
            item.BackColor = visible ? Color.FromArgb(45, 93, 160) : Color.FromArgb(236, 238, 242);
            item.ForeColor = visible ? Color.White : Color.FromArgb(50, 55, 65);
        }

        internal sealed class MetadataTagOption
        {
            public readonly string Name;
            public readonly int Value;

            public MetadataTagOption(string name, Plugin.MetaDataType value)
            {
                Name = name;
                Value = (int)value;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>Four distinct mode numbers 0..3, e.g. "0,2,1,3"; null when the text is not a valid order.</summary>


        /// <summary>Four 0/1 flags (indexed by mode number); at least one must be on, otherwise null.</summary>


        /// <summary>
        /// Running order of the display modes (wheel button): tick = used, untick = skipped; Move up / Move down
        /// change the order. At least one mode always stays ticked.
        /// </summary>


        /// <summary>
        /// A + or - button: neutral grey rounded square whose symbol is drawn (anti-aliased, centred and crisp at any
        /// display scaling). Hover darkens it a little; a disabled one is dimmed.
        /// </summary>
        private static void StyleGlyphButton(Button button, bool plus)
        {
            button.Text = string.Empty;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = button.BackColor;
            button.FlatAppearance.MouseDownBackColor = button.BackColor;
            button.Cursor = Cursors.Hand;
            bool hover = false;
            button.MouseEnter += delegate { hover = true; button.Invalidate(); };
            button.MouseLeave += delegate { hover = false; button.Invalidate(); };
            button.EnabledChanged += delegate { button.Invalidate(); };
            button.Paint += delegate(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool enabled = button.Enabled;
                bool pressed = enabled && hover && (Control.MouseButtons & MouseButtons.Left) != 0;
                Color fill = !enabled ? Color.FromArgb(246, 246, 248)
                    : pressed ? Color.FromArgb(214, 216, 222)
                    : hover ? Color.FromArgb(230, 232, 237) : Color.FromArgb(243, 244, 247);
                Color border = enabled ? Color.FromArgb(176, 180, 190) : Color.FromArgb(218, 220, 226);
                Color glyph = enabled ? Color.FromArgb(70, 75, 88) : Color.FromArgb(185, 188, 196);
                RectangleF r = new RectangleF(0.5f, 0.5f, button.ClientSize.Width - 1f, button.ClientSize.Height - 1f);
                using (GraphicsPath path = GlyphButtonShape(r, 7f))
                using (SolidBrush fillBrush = new SolidBrush(fill))
                using (Pen borderPen = new Pen(border, 1f))
                {
                    g.FillPath(fillBrush, path);
                    g.DrawPath(borderPen, path);
                }
                float arm = Math.Max(5f, Math.Min(r.Width, r.Height) * 0.26f);
                float cx = r.Left + r.Width / 2f;
                float cy = r.Top + r.Height / 2f;
                using (Pen glyphPen = new Pen(glyph, Math.Max(2f, Math.Min(r.Width, r.Height) / 13f)))
                {
                    glyphPen.StartCap = LineCap.Round;
                    glyphPen.EndCap = LineCap.Round;
                    g.DrawLine(glyphPen, cx - arm, cy, cx + arm, cy);
                    if (plus)
                        g.DrawLine(glyphPen, cx, cy - arm, cx, cy + arm);
                }
            };
        }

        private static GraphicsPath GlyphButtonShape(RectangleF bounds, float radius)
        {
            float d = Math.Max(1f, Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>The last remaining tag row cannot be removed, so its - button is dimmed.</summary>
        private static void UpdateTagRemoveButtons(FlowLayoutPanel rows)
        {
            bool canRemove = rows.Controls.Count > 1;
            foreach (Control row in rows.Controls)
                foreach (Button button in row.Controls.OfType<Button>())
                    button.Enabled = canRemove;
        }


        private static void ResizeTrackInfoTagCard(Panel card, FlowLayoutPanel rows)
        {
            if (card == null || rows == null)
                return;
            rows.Width = Math.Max(0, card.ClientSize.Width - 36);
            rows.Height = rows.Controls.Count * 38;
            foreach (Control row in rows.Controls)
                row.Width = rows.ClientSize.Width;
            card.Height = 48 + rows.Height + 14;
            FlowLayoutPanel cards = card.Parent as FlowLayoutPanel;
            if (cards != null)
                ResizeSettingsColumn(cards);
        }

        internal static MetadataTagOption[] CreateTrackInfoTagOptions()
        {
            List<MetadataTagOption> options = new List<MetadataTagOption>
            {
                new MetadataTagOption("Track title", Plugin.MetaDataType.TrackTitle),
                new MetadataTagOption("Artist", Plugin.MetaDataType.Artist),
                new MetadataTagOption("Album", Plugin.MetaDataType.Album),
                new MetadataTagOption("Album artist", Plugin.MetaDataType.AlbumArtist),
                new MetadataTagOption("Genre", Plugin.MetaDataType.Genre),
                new MetadataTagOption("Composer", Plugin.MetaDataType.Composer),
                new MetadataTagOption("Track number", Plugin.MetaDataType.TrackNo),
                new MetadataTagOption("Disc number", Plugin.MetaDataType.DiscNo),
                new MetadataTagOption("BPM", Plugin.MetaDataType.BeatsPerMin),
                new MetadataTagOption("Tempo", Plugin.MetaDataType.Tempo),
                new MetadataTagOption("Publisher", Plugin.MetaDataType.Publisher),
                new MetadataTagOption("Grouping", Plugin.MetaDataType.Grouping),
                new MetadataTagOption("Comment", Plugin.MetaDataType.Comment)
            };
            Plugin.MetaDataType[] customTags =
            {
                Plugin.MetaDataType.Custom1, Plugin.MetaDataType.Custom2, Plugin.MetaDataType.Custom3,
                Plugin.MetaDataType.Custom4, Plugin.MetaDataType.Custom5, Plugin.MetaDataType.Custom6,
                Plugin.MetaDataType.Custom7, Plugin.MetaDataType.Custom8, Plugin.MetaDataType.Custom9,
                Plugin.MetaDataType.Custom10, Plugin.MetaDataType.Custom11, Plugin.MetaDataType.Custom12,
                Plugin.MetaDataType.Custom13, Plugin.MetaDataType.Custom14, Plugin.MetaDataType.Custom15,
                Plugin.MetaDataType.Custom16, Plugin.MetaDataType.Custom17, Plugin.MetaDataType.Custom18,
                Plugin.MetaDataType.Custom19, Plugin.MetaDataType.Custom20
            };
            for (int i = 0; i < customTags.Length; i++)
                options.Add(new MetadataTagOption("Custom " + (i + 1), customTags[i]));
            return options.ToArray();
        }

        internal static MetadataTagOption[] CreateVirtualTagOptions()
        {
            Plugin.MetaDataType[] virtualTags =
            {
                Plugin.MetaDataType.Virtual1, Plugin.MetaDataType.Virtual2, Plugin.MetaDataType.Virtual3,
                Plugin.MetaDataType.Virtual4, Plugin.MetaDataType.Virtual5, Plugin.MetaDataType.Virtual6,
                Plugin.MetaDataType.Virtual7, Plugin.MetaDataType.Virtual8, Plugin.MetaDataType.Virtual9,
                Plugin.MetaDataType.Virtual10, Plugin.MetaDataType.Virtual11, Plugin.MetaDataType.Virtual12,
                Plugin.MetaDataType.Virtual13, Plugin.MetaDataType.Virtual14, Plugin.MetaDataType.Virtual15,
                Plugin.MetaDataType.Virtual16, Plugin.MetaDataType.Virtual17, Plugin.MetaDataType.Virtual18,
                Plugin.MetaDataType.Virtual19, Plugin.MetaDataType.Virtual20, Plugin.MetaDataType.Virtual21,
                Plugin.MetaDataType.Virtual22, Plugin.MetaDataType.Virtual23, Plugin.MetaDataType.Virtual24,
                Plugin.MetaDataType.Virtual25, Plugin.MetaDataType.Virtual26, Plugin.MetaDataType.Virtual27,
                Plugin.MetaDataType.Virtual28, Plugin.MetaDataType.Virtual29, Plugin.MetaDataType.Virtual30,
                Plugin.MetaDataType.Virtual31, Plugin.MetaDataType.Virtual32, Plugin.MetaDataType.Virtual33,
                Plugin.MetaDataType.Virtual34, Plugin.MetaDataType.Virtual35, Plugin.MetaDataType.Virtual36,
                Plugin.MetaDataType.Virtual37, Plugin.MetaDataType.Virtual38, Plugin.MetaDataType.Virtual39,
                Plugin.MetaDataType.Virtual40, Plugin.MetaDataType.Virtual41, Plugin.MetaDataType.Virtual42,
                Plugin.MetaDataType.Virtual43, Plugin.MetaDataType.Virtual44, Plugin.MetaDataType.Virtual45,
                Plugin.MetaDataType.Virtual46, Plugin.MetaDataType.Virtual47, Plugin.MetaDataType.Virtual48,
                Plugin.MetaDataType.Virtual49, Plugin.MetaDataType.Virtual50
            };
            return virtualTags.Select((tag, index) =>
            {
                string label = LookupFieldName(tag);
                return new MetadataTagOption(
                    string.IsNullOrWhiteSpace(label) ? "Virtual " + (index + 1) : label.Trim(), tag);
            }).ToArray();
        }

        /// <summary>The name MusicBee shows for a field (your custom virtual tag labels). Null when unavailable.</summary>
        private static string LookupFieldName(MetaDataType tag)
        {
            try
            {
                object api = _fieldNameApi;
                if (api == null)
                    return null;
                System.Reflection.FieldInfo field = api.GetType().GetField("Setting_GetFieldName");
                Delegate lookup = field != null ? field.GetValue(api) as Delegate : null;
                if (lookup == null)
                {
                    if (!_fieldNameLookupLogged)
                    {
                        _fieldNameLookupLogged = true;
                        PluginLog.Message("MusicBee API has no Setting_GetFieldName; virtual tags keep their numbers");
                    }
                    return null;
                }
                return lookup.DynamicInvoke(tag) as string;
            }
            catch (Exception ex)
            {
                if (!_fieldNameLookupLogged)
                {
                    _fieldNameLookupLogged = true;
                    PluginLog.Error("read field name", ex);
                }
                return null;
            }
        }

        /// <summary>The WaveSurfer-style controls of one waveform mode (Average or Peaks).</summary>


        private static ComboBox CreateFontFamilyCombo(string selectedFamily)
        {
            ComboBox combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
            foreach (FontFamily family in FontFamily.Families)
                combo.Items.Add(family.Name);
            int familyIndex = combo.Items.IndexOf(selectedFamily);
            combo.SelectedIndex = familyIndex >= 0 ? familyIndex : Math.Max(0, combo.Items.IndexOf("Segoe UI"));
            return combo;
        }

        private static Panel CreateSettingsPage(TabControl tabs, string name, bool twoColumns = false)
        {
            TabPage page = new TabPage(name) { BackColor = Color.FromArgb(244, 244, 247), Padding = new Padding(14) };
            Panel scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = page.BackColor };
            FlowLayoutPanel[] columns;
            if (twoColumns)
            {
                Panel columnHost = new Panel
                {
                    Location = Point.Empty,
                    Margin = Padding.Empty,
                    Tag = scroll
                };
                columns = new[]
                {
                    CreateSettingsColumn(columnHost),
                    CreateSettingsColumn(columnHost)
                };
                columnHost.Controls.AddRange(columns);
                scroll.Controls.Add(columnHost);
                scroll.Resize += delegate
                {
                    columnHost.Location = Point.Empty;
                    columnHost.Width = scroll.ClientSize.Width;
                    int columnWidth = Math.Max(0, (columnHost.ClientSize.Width - 12) / 2);
                    for (int i = 0; i < columns.Length; i++)
                    {
                        columns[i].Location = new Point(i * (columnWidth + 12), 0);
                        columns[i].Width = columnWidth;
                        ResizeSettingsColumn(columns[i]);
                    }
                    columnHost.Height = columns.Max(column => column.Height);
                    scroll.AutoScrollMinSize = new Size(0, columnHost.Height);
                };
            }
            else
            {
                columns = new[] { CreateSettingsColumn(scroll) };
                scroll.Controls.Add(columns[0]);
                scroll.Resize += delegate
                {
                    columns[0].Location = Point.Empty;
                    columns[0].Width = scroll.ClientSize.Width;
                    ResizeSettingsColumn(columns[0]);
                    scroll.AutoScrollMinSize = new Size(0, columns[0].Height);
                };
            }
            page.Controls.Add(scroll);
            tabs.TabPages.Add(page);
            page.Tag = twoColumns ? (object)columns : columns[0];
            return page;
        }

        private static FlowLayoutPanel CreateSettingsColumn(Control parent)
        {
            return new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Location = Point.Empty,
                Height = 0,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Tag = parent
            };
        }

        private static void ResizeSettingsColumn(FlowLayoutPanel column)
        {
            foreach (Control card in column.Controls)
                card.Width = column.ClientSize.Width;
            column.Height = column.Controls.Cast<Control>()
                .Sum(card => card.Height + card.Margin.Vertical);
            Panel host = column.Parent as Panel;
            Panel scroll = host != null && host.Tag is Panel
                ? (Panel)host.Tag : host;
            if (host != null && host.Controls.Count > 1)
                host.Height = host.Controls.Cast<Control>().Max(child => child.Height);
            if (scroll != null && !scroll.IsDisposed)
                scroll.AutoScrollMinSize = new Size(0, host == null ? column.Height : host.Height);
        }

        private static Panel CreateSlider(int value, int minimum, int maximum, string unit, int tickFrequency)
        {
            return CreateSlider(value, minimum, maximum, unit, tickFrequency,
                current => current + " " + unit);
        }

        private static Panel CreateSlider(int value, int minimum, int maximum, string unit, int tickFrequency,
            Func<int, string> formatValue)
        {
            Panel container = new Panel { Height = 40, Width = 300, Margin = Padding.Empty };
            NumericUpDown manualValue = new NumericUpDown
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = Math.Max(minimum, Math.Min(maximum, value)),
                DecimalPlaces = 0,
                ThousandsSeparator = false,
                TextAlign = HorizontalAlignment.Center,
                Location = new Point(0, 7),
                Size = new Size(62, 24),
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                AccessibleName = "Exact slider value"
            };
            TrackBar slider = new TrackBar
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = Math.Max(minimum, Math.Min(maximum, value)),
                TickFrequency = Math.Max(1, tickFrequency * 5),
                TickStyle = TickStyle.None,
                SmallChange = Math.Max(1, tickFrequency),
                LargeChange = Math.Max(1, tickFrequency * 5),
                Height = 34,
                Location = new Point(66, 2),
                Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
                Width = 154
            };
            Label currentValue = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(95, 98, 107),
                Location = new Point(226, 5),
                Size = new Size(74, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Text = formatValue(value)
            };
            slider.ValueChanged += delegate
            {
                if (manualValue.Value != slider.Value)
                    manualValue.Value = slider.Value;
                currentValue.Text = formatValue(slider.Value);
            };
            manualValue.ValueChanged += delegate
            {
                int selectedValue = Decimal.ToInt32(manualValue.Value);
                if (slider.Value != selectedValue)
                    slider.Value = selectedValue;
            };
            container.Resize += delegate
            {
                slider.Width = Math.Max(0, container.ClientSize.Width -
                    manualValue.Width - currentValue.Width - 16);
                slider.Location = new Point(manualValue.Right + 4, 2);
                currentValue.Location = new Point(container.ClientSize.Width - currentValue.Width, 5);
            };
            container.Controls.Add(manualValue);
            container.Controls.Add(slider);
            container.Controls.Add(currentValue);
            container.Tag = slider;
            return container;
        }

        private static FlowLayoutPanel CreateMiddleRow(CheckBox enabled, Button color)
        {
            color.Text = "Middle";
            color.Width = 96;
            color.Height = 30;
            color.Margin = new Padding(3, 1, 3, 1);
            FlowLayoutPanel row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            row.Controls.Add(enabled);
            row.Controls.Add(color);
            return row;
        }

        private static CheckBox CreateSettingCheckBox(string text, bool isChecked)
        {
            return new CheckBox
            {
                Text = text,
                Checked = isChecked,
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 69, 78),
                Margin = new Padding(3, 5, 3, 2)
            };
        }


        private static Panel CreateSpacingSelector(int value)
        {
            return CreateSlider(value, 0, 80, "px", 1);
        }

        /// <summary>Colour slots (see PlayerControlOnColors) edited in a toggle button's settings.</summary>
        private static int[] OnColorSlots(int action)
        {
            switch (action)
            {
                case 5: return new[] { 0 };
                case 6: return new[] { 1 };
                case 7: return new[] { 2, 3 };
                case 8: return new[] { 4, 5 };
                default: return new int[0];
            }
        }

        private static string[] GetPlayerControlStateNames(int action)
        {
            switch (action)
            {
                case 1: return new[] { "Paused / play", "Playing / pause" };
                case 4: return new[] { "Unmuted", "Muted" };
                case 5: return new[] { "Equaliser off", "Equaliser on" };
                case 6: return new[] { "Scrobbling off", "Scrobbling on" };
                case 7: return new[] { "Shuffle off", "Shuffle on", "Auto-DJ" };
                case 8: return new[] { "Repeat off", "Repeat all", "Repeat one" };
                default: return new string[0];
            }
        }

        private string SaveCustomPlayerIcon(string sourcePath, int action, int state, IWin32Window owner)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                return string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(_settingsDirectory))
                    throw new InvalidOperationException("The plugin settings directory is unavailable.");
                string iconDirectory = Path.Combine(_settingsDirectory, "Icons");
                Directory.CreateDirectory(iconDirectory);
                string extension = Path.GetExtension(sourcePath);
                string name = state < 0
                    ? "PlayerButton" + action.ToString(CultureInfo.InvariantCulture)
                    : "PlayerButton" + action.ToString(CultureInfo.InvariantCulture) + "_State" +
                        state.ToString(CultureInfo.InvariantCulture);
                string destination = Path.Combine(iconDirectory, name + extension);
                if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destination),
                    StringComparison.OrdinalIgnoreCase))
                    File.Copy(sourcePath, destination, true);
                return destination;
            }
            catch (Exception ex)
            {
                TracePluginError("copy custom player icon into plugin data folder", ex);
                MessageBox.Show(owner,
                    "The custom icon could not be copied into the plugin's PlayerBarInMainPlayer folder.",
                    "Save button icon", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private static int SliderValue(Panel sliderPanel)
        {
            return ((TrackBar)sliderPanel.Tag).Value;
        }

        private static Button CreateColorButton(Color color)
        {
            return new Button
            {
                Text = "Choose color",
                Width = 150,
                Height = 30,
                BackColor = color,
                ForeColor = color.GetBrightness() < 0.5f ? Color.White : Color.Black,
                FlatStyle = FlatStyle.Flat,
                Tag = color,
                Anchor = AnchorStyles.Right
            };
        }

        private static void ChooseColor(Button button)
        {
            using (ColorDialog dialog = new ColorDialog { Color = (Color)button.Tag, FullOpen = true })
            {
                if (dialog.ShowDialog(button.FindForm()) != DialogResult.OK)
                    return;
                button.Tag = dialog.Color;
                button.BackColor = dialog.Color;
                button.ForeColor = dialog.Color.GetBrightness() < 0.5f ? Color.White : Color.Black;
            }
        }

        /// <summary>Caption sized from its own text, so it is never clipped at any display scaling.</summary>

        /// <summary>
        /// Height a settings row really needs. A never-shown AutoSize FlowLayoutPanel (the "Use" + "Middle" pair)
        /// still reports the 100 px default height, which made that row three times too tall.
        /// </summary>
        private static int RowControlHeight(Control control)
        {
            FlowLayoutPanel flow = control as FlowLayoutPanel;
            if (flow != null && flow.AutoSize)
                return flow.GetPreferredSize(Size.Empty).Height;
            return control.Height;
        }

        /// <summary>A square-framed group of rows (one gradient set) to place inside a card with a null row key.</summary>
        private static GroupBox CreateSettingsGroup(string title, KeyValuePair<string, Control>[] rows,
            int minRowHeight = 42, float labelPercent = 40f)
        {
            int rowsHeight = rows.Sum(row => Math.Max(minRowHeight, RowControlHeight(row.Value)));
            GroupBox group = new GroupBox
            {
                Text = title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 45, 55),
                BackColor = Color.White,
                Height = 34 + rowsHeight,
                Margin = new Padding(0, 0, 0, 8)
            };
            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = rows.Length,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(80, 85, 95),
                Padding = new Padding(8, 0, 8, 0)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, labelPercent));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f - labelPercent));
            for (int i = 0; i < rows.Length; i++)
            {
                Label label = new Label
                {
                    Text = rows[i].Key,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(80, 85, 95),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                Control input = rows[i].Value;
                if (input is Panel && input.Tag is TrackBar)
                    input.Dock = DockStyle.Fill;
                else if (input.Dock != DockStyle.Fill)
                    input.Anchor = AnchorStyles.Right;
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(minRowHeight, RowControlHeight(input))));
                table.Controls.Add(label, 0, i);
                table.Controls.Add(input, 1, i);
            }
            group.Controls.Add(table);
            return group;
        }

        private static void AddSettingsCard(FlowLayoutPanel parent, string title, KeyValuePair<string, Control>[] rows)
        {
            int rowsHeight = rows.Sum(row => Math.Max(42, row.Value.Height));
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Width = Math.Max(0, parent.ClientSize.Width),
                Height = 62 + rowsHeight,
                Margin = new Padding(0, 0, 0, 10),
            };
            Label heading = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 45, 55),
                Location = new Point(18, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoSize = false,
                AutoEllipsis = true,
                Height = 32,
                Width = Math.Max(120, card.Width - 36),
                TextAlign = ContentAlignment.MiddleLeft
            };
            TableLayoutPanel table = new TableLayoutPanel
            {
                Location = new Point(18, 46),
                Size = new Size(Math.Max(0, card.Width - 36), rowsHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = rows.Length,
                BackColor = Color.White,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].Key == null)
                {
                    // Framed group: spans both columns.
                    Control group = rows[i].Value;
                    group.Dock = DockStyle.Fill;
                    table.RowStyles.Add(new RowStyle(SizeType.Absolute, group.Height));
                    table.Controls.Add(group, 0, i);
                    table.SetColumnSpan(group, 2);
                    continue;
                }
                Label label = new Label
                {
                    Text = rows[i].Key,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(80, 85, 95),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                Control input = rows[i].Value;
                if (input is Panel && input.Tag is TrackBar)
                    input.Dock = DockStyle.Fill;
                else if (input.Dock != DockStyle.Fill)
                    input.Anchor = AnchorStyles.Right;
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(42, input.Height)));
                table.Controls.Add(label, 0, i);
                table.Controls.Add(input, 1, i);
            }
            card.Controls.Add(heading);
            card.Controls.Add(table);
            card.Resize += delegate
            {
                heading.Width = Math.Max(120, card.ClientSize.Width - 36);
                table.Size = new Size(Math.Max(0, card.ClientSize.Width - 36), Math.Max(0, card.ClientSize.Height - 56));
            };
            parent.Controls.Add(card);
            ResizeSettingsColumn(parent);
        }

        private static void CopySettings(GradientTheaterSettings source, GradientTheaterSettings destination)
        {
            destination.LoggingEnabled = source.LoggingEnabled;
            destination.ShowPlayerControls = source.ShowPlayerControls;
            destination.ShowVolumeSlider = source.ShowVolumeSlider;
            destination.PlayerControlButtonSizes = (int[])source.PlayerControlButtonSizes.Clone();
            destination.PlayerControlCornerPercents = (int[])source.PlayerControlCornerPercents.Clone();
            destination.PlayerControlSquareCornerRadii = (int[])source.PlayerControlSquareCornerRadii.Clone();
            destination.PlayerControlIconPercents = (int[])source.PlayerControlIconPercents.Clone();
            destination.PlayerControlIconOffsetX = (int[])source.PlayerControlIconOffsetX.Clone();
            destination.PlayerControlIconOffsetY = (int[])source.PlayerControlIconOffsetY.Clone();
            destination.PlayerControlOnColors = (int[])source.PlayerControlOnColors.Clone();
            destination.PlayerControlIconColorEnabled = (bool[])source.PlayerControlIconColorEnabled.Clone();
            destination.PlayerControlIconColors = (int[])source.PlayerControlIconColors.Clone();
            destination.PlayerControlFaceColors = (int[])source.PlayerControlFaceColors.Clone();
            destination.PlayerControlSpacing = source.PlayerControlSpacing;
            destination.PlayerControlVolumeWidth = source.PlayerControlVolumeWidth;
            destination.PlayerControlsHorizontalOffset = source.PlayerControlsHorizontalOffset;
            destination.PlayerControlsVerticalOffset = source.PlayerControlsVerticalOffset;
            destination.PlayerBarButtonStyle = source.PlayerBarButtonStyle;
            destination.PlayerBarNeumorphDistance = source.PlayerBarNeumorphDistance;
            destination.PlayerBarIconRoundness = source.PlayerBarIconRoundness;
            destination.PlayerBarNeumorphStrength = source.PlayerBarNeumorphStrength;
            destination.PlayerControlButtonVisible = (bool[])source.PlayerControlButtonVisible.Clone();
            destination.PlayerControlElementSides = (int[])source.PlayerControlElementSides.Clone();
            destination.PlayerControlElementSpacing = (int[])source.PlayerControlElementSpacing.Clone();
            destination.PlayerControlElementOrder = (int[])source.PlayerControlElementOrder.Clone();
            destination.PlayerControlCustomIcons = (string[])source.PlayerControlCustomIcons.Clone();
            destination.PlayerControlStateCustomIcons = (string[])source.PlayerControlStateCustomIcons.Clone();
            destination.CustomButtonExists = (bool[])source.CustomButtonExists.Clone();
            destination.CustomButtonActionTypes = (int[])source.CustomButtonActionTypes.Clone();
            destination.CustomButtonActionValues = (string[])source.CustomButtonActionValues.Clone();
            destination.CustomButtonNames = (string[])source.CustomButtonNames.Clone();
            destination.ProgressBarShowTags = source.ProgressBarShowTags;
            destination.ProgressBarTagPreset = source.ProgressBarTagPreset;
            destination.ProgressBarTagFontSize = source.ProgressBarTagFontSize;
            destination.ProgressBarTagGap = source.ProgressBarTagGap;
            destination.ProgressBarTagColorArgb = source.ProgressBarTagColorArgb;
            destination.TrackInfoTag = source.TrackInfoTag;
            destination.TrackInfoTags = source.TrackInfoTags;
            destination.ArtworkPopupSize = source.ArtworkPopupSize;
            destination.ArtworkPopupOffsetX = source.ArtworkPopupOffsetX;
            destination.ArtworkPopupOffsetY = source.ArtworkPopupOffsetY;
            destination.ArtworkPopupCorner = source.ArtworkPopupCorner;
            destination.ArtworkPopupStyle = source.ArtworkPopupStyle;
            destination.ArtworkPopupNeumorphDistance = source.ArtworkPopupNeumorphDistance;
            destination.ArtworkPopupInsideWidth = source.ArtworkPopupInsideWidth;
            destination.ArtworkPopupInsideStrength = source.ArtworkPopupInsideStrength;
            destination.ArtworkPopupBorderWidth = source.ArtworkPopupBorderWidth;
            destination.ArtworkPopupBorderTopArgb = source.ArtworkPopupBorderTopArgb;
            destination.ArtworkPopupBorderBottomArgb = source.ArtworkPopupBorderBottomArgb;
            destination.ArtworkPopupBorderMiddleEnabled = source.ArtworkPopupBorderMiddleEnabled;
            destination.ArtworkPopupBorderMiddleArgb = source.ArtworkPopupBorderMiddleArgb;
            destination.ProgressBarNeumorphic = source.ProgressBarNeumorphic;
            destination.ProgressBarMiniDisplay = source.ProgressBarMiniDisplay;
            destination.ProgressBarTimesAbove = source.ProgressBarTimesAbove;
            destination.ProgressBarTimeGap = source.ProgressBarTimeGap;
            destination.MiniDisplayCornerRadius = source.MiniDisplayCornerRadius;
            destination.MiniDisplayBorderStyle = source.MiniDisplayBorderStyle;
            destination.MiniDisplayBorderWidth = source.MiniDisplayBorderWidth;
            destination.MiniDisplayNeumorphDistance = source.MiniDisplayNeumorphDistance;
            destination.MiniDisplayBorderTopArgb = source.MiniDisplayBorderTopArgb;
            destination.MiniDisplayBorderBottomArgb = source.MiniDisplayBorderBottomArgb;
            destination.MiniDisplayBorderMiddleArgb = source.MiniDisplayBorderMiddleArgb;
            destination.MiniDisplayFillTopArgb = source.MiniDisplayFillTopArgb;
            destination.MiniDisplayFillBottomArgb = source.MiniDisplayFillBottomArgb;
            destination.MiniDisplayFillMiddleArgb = source.MiniDisplayFillMiddleArgb;
            destination.MiniDisplayShowBorder = source.MiniDisplayShowBorder;
            destination.MiniDisplayBorderMiddleEnabled = source.MiniDisplayBorderMiddleEnabled;
            destination.MiniDisplayFillEnabled = source.MiniDisplayFillEnabled;
            destination.MiniDisplayFillMiddleEnabled = source.MiniDisplayFillMiddleEnabled;
            destination.ProgressBarMiniPadding = source.ProgressBarMiniPadding;
            destination.ProgressBarMiniLength = source.ProgressBarMiniLength;
            destination.RatingMiniDisplay = source.RatingMiniDisplay;
            destination.PlayIconOffsetX = source.PlayIconOffsetX;
            destination.PlayIconOffsetY = source.PlayIconOffsetY;
            destination.PauseIconOffsetX = source.PauseIconOffsetX;
            destination.PauseIconOffsetY = source.PauseIconOffsetY;
            destination.PlayerControlElementOffsetY = (int[])source.PlayerControlElementOffsetY.Clone();
            destination.PlayerControlElementOffsetX = (int[])source.PlayerControlElementOffsetX.Clone();
            destination.IntegratedToolbarVisible = (bool[])source.IntegratedToolbarVisible.Clone();
            destination.IntegratedToolbarWidths = (int[])source.IntegratedToolbarWidths.Clone();
            destination.IntegratedToolbarHeights = (int[])source.IntegratedToolbarHeights.Clone();
            destination.IntegratedToolbarPedestalHorizontalGap =
                (int[])source.IntegratedToolbarPedestalHorizontalGap.Clone();
            destination.IntegratedToolbarPedestalVerticalGap =
                (int[])source.IntegratedToolbarPedestalVerticalGap.Clone();
            destination.IntegratedToolbarPedestalCornerRadius =
                (int[])source.IntegratedToolbarPedestalCornerRadius.Clone();
            destination.IntegratedToolbarPedestalColorArgb =
                (int[])source.IntegratedToolbarPedestalColorArgb.Clone();
            destination.IntegratedLoudnessLabels = (string[])source.IntegratedLoudnessLabels.Clone();
            destination.IntegratedLoudnessActiveColors = (int[])source.IntegratedLoudnessActiveColors.Clone();
            destination.IntegratedToolbarCornerRadius = source.IntegratedToolbarCornerRadius;
            destination.IntegratedToolbarStyle = source.IntegratedToolbarStyle;
            destination.IntegratedToolbarNeumorphDistance = source.IntegratedToolbarNeumorphDistance;
            destination.IntegratedToolbarNeumorphStrength = source.IntegratedToolbarNeumorphStrength;
            destination.IntegratedOutputPresetGap = source.IntegratedOutputPresetGap;
            destination.IntegratedOutputButtonWidthPercent = source.IntegratedOutputButtonWidthPercent;
            destination.IntegratedLoudnessHorizontalGap = source.IntegratedLoudnessHorizontalGap;
            destination.IntegratedLoudnessVerticalGap = source.IntegratedLoudnessVerticalGap;
            destination.IntegratedToolbarIdleColorArgb = source.IntegratedToolbarIdleColorArgb;
            destination.IntegratedEqIconSize = source.IntegratedEqIconSize;
            destination.IntegratedOutputIconStretchHorizontal =
                source.IntegratedOutputIconStretchHorizontal;
            destination.IntegratedOutputIconStretchVertical =
                source.IntegratedOutputIconStretchVertical;
            destination.IntegratedEqIconOffsetX = source.IntegratedEqIconOffsetX;
            destination.IntegratedEqIconOffsetY = source.IntegratedEqIconOffsetY;
            destination.IntegratedEqIconColorArgb = source.IntegratedEqIconColorArgb;
            destination.IntegratedEqActiveColorArgb = source.IntegratedEqActiveColorArgb;
            destination.IntegratedPresetsIconWidth = source.IntegratedPresetsIconWidth;
            destination.IntegratedPresetsIconHeight = source.IntegratedPresetsIconHeight;
            destination.IntegratedPresetsIconColorArgb = source.IntegratedPresetsIconColorArgb;
            destination.IntegratedLoudnessToggleTextSize = source.IntegratedLoudnessToggleTextSize;
            destination.IntegratedLoudnessModeTextSize = source.IntegratedLoudnessModeTextSize;
            destination.IntegratedLoudnessTextColorArgb = source.IntegratedLoudnessTextColorArgb;
            destination.ProgressBarTagOffsetY = source.ProgressBarTagOffsetY;
            destination.VolumeSliderNeumorphic = source.VolumeSliderNeumorphic;
            destination.VolumeKnobColorArgb = source.VolumeKnobColorArgb;
            destination.VolumeSliderThickness = source.VolumeSliderThickness;
            destination.ProgressBarTagInsetLeft = source.ProgressBarTagInsetLeft;
            destination.ProgressBarTagInsetRight = source.ProgressBarTagInsetRight;
            destination.SpacerExists = (bool[])source.SpacerExists.Clone();
            destination.SpacerWidths = (int[])source.SpacerWidths.Clone();
            destination.ShowPlaybackProgress = source.ShowPlaybackProgress;
            destination.PlaybackProgressWidthPercent = source.PlaybackProgressWidthPercent;
            destination.PlayerBarProgressSpacing = source.PlayerBarProgressSpacing;
            destination.ProgressBarWidth = source.ProgressBarWidth;
            destination.ProgressBarThickness = source.ProgressBarThickness;
            destination.PlaybackTimeFontSize = source.PlaybackTimeFontSize;
            destination.ShowRemainingTime = source.ShowRemainingTime;
            destination.BackgroundTopArgb = source.BackgroundTopArgb;
            destination.BackgroundBottomArgb = source.BackgroundBottomArgb;
            destination.BackgroundMiddleEnabled = source.BackgroundMiddleEnabled;
            destination.BackgroundMiddleArgb = source.BackgroundMiddleArgb;
            destination.ShowRating = source.ShowRating;
            destination.RatingStarSize = source.RatingStarSize;
            destination.RatingOffsetX = source.RatingOffsetX;
            destination.RatingOffsetY = source.RatingOffsetY;
            destination.RatingFilledArgb = source.RatingFilledArgb;
            destination.RatingEmptyArgb = source.RatingEmptyArgb;
            destination.RotateRating180 = source.RotateRating180;
        }

        private static void MigrateLegacyPluginDataDirectory(
            string pluginDirectory, string destinationDirectory, string legacyDirectoryName)
        {
            string legacyDirectory = Path.Combine(pluginDirectory, legacyDirectoryName);
            if (!Directory.Exists(legacyDirectory))
                return;

            if (!Directory.Exists(destinationDirectory))
            {
                try
                {
                    Directory.Move(legacyDirectory, destinationDirectory);
                    return;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Could not move legacy plugin data directory: " + ex);
                }
            }

            try { Directory.CreateDirectory(destinationDirectory); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not create PlayerBarInMainPlayer data directory: " + ex);
                return;
            }

            string[] legacyFiles;
            try { legacyFiles = Directory.GetFiles(legacyDirectory, "*", SearchOption.AllDirectories); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not enumerate legacy plugin data: " + ex);
                return;
            }

            string legacyRoot = Path.GetFullPath(legacyDirectory).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;
            foreach (string source in legacyFiles)
            {
                string relativePath = source.Substring(legacyRoot.Length);
                string destination = Path.Combine(destinationDirectory, relativePath);
                try
                {
                    if (File.Exists(destination))
                        continue;
                    string destinationFolder = Path.GetDirectoryName(destination);
                    if (!string.IsNullOrEmpty(destinationFolder))
                        Directory.CreateDirectory(destinationFolder);
                    File.Move(source, destination);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Could not migrate legacy plugin data file " +
                        relativePath + ": " + ex);
                }
            }
        }

        private bool LoadSettings(string settingsFileOverride = null)
        {
            try
            {
                List<string> settingsPaths = new List<string>();
                if (!string.IsNullOrWhiteSpace(settingsFileOverride))
                {
                    string overrideDirectory = Directory.Exists(settingsFileOverride)
                        ? settingsFileOverride
                        : Path.GetDirectoryName(settingsFileOverride);
                    if (Directory.Exists(settingsFileOverride) ||
                        string.Equals(Path.GetExtension(settingsFileOverride), ".profile",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        if (!Directory.Exists(settingsFileOverride))
                        {
                            string profileName = Path.GetFileNameWithoutExtension(settingsFileOverride);
                            overrideDirectory = Path.Combine(overrideDirectory, profileName);
                        }
                        foreach (string fileName in new[]
                        {
                            "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                        })
                        {
                            string path = Path.Combine(overrideDirectory, fileName);
                            if (File.Exists(path))
                                settingsPaths.Add(path);
                        }
                    }
                    else if (Directory.Exists(overrideDirectory) &&
                        new[] { "Display.settings", "Player.settings", "Text.settings", "Window.settings" }
                            .Contains(Path.GetFileName(settingsFileOverride), StringComparer.OrdinalIgnoreCase))
                    {
                        settingsPaths.AddRange(new[] { "Display.settings", "Player.settings", "Text.settings", "Window.settings" }
                            .Select(fileName => Path.Combine(overrideDirectory, fileName))
                            .Where(File.Exists));
                    }
                    else
                        settingsPaths.Add(settingsFileOverride);
                }
                else
                {
                    string pluginDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                    if (string.IsNullOrWhiteSpace(pluginDirectory))
                        throw new InvalidOperationException("Could not determine the plugin installation directory.");
                    string legacyPluginDataDirectory = Path.Combine(pluginDirectory, "GradientTheatreMode");
                    _settingsDirectory = Path.Combine(pluginDirectory, "PlayerBarInMainPlayer");
                    _settingsFilePath = _settingsDirectory;
                    MigrateLegacyPluginDataDirectory(pluginDirectory, _settingsDirectory, "NowPlayingSection");
                    MigrateLegacyPluginDataDirectory(pluginDirectory, _settingsDirectory, "GradientTheatreMode");
                    Directory.CreateDirectory(_settingsDirectory);
                    foreach (string fileName in new[]
                    {
                        "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                    })
                    {
                        string path = Path.Combine(_settingsDirectory, fileName);
                        if (!File.Exists(path))
                            path = Path.Combine(legacyPluginDataDirectory, fileName);
                        if (File.Exists(path))
                            settingsPaths.Add(path);
                    }

                    if (settingsPaths.Count == 0)
                    {
                        string legacyDirectory = _api.Setting_GetPersistentStoragePath != null
                            ? _api.Setting_GetPersistentStoragePath()
                            : null;
                        if (string.IsNullOrWhiteSpace(legacyDirectory))
                            legacyDirectory = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MusicBee");
                        string[] legacyPaths =
                        {
                            Path.Combine(pluginDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(_settingsDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(legacyPluginDataDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(legacyDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                "MusicBee", "GradientTheatreMode", "GradientTheaterMode.settings")
                        };
                        string legacyPath = legacyPaths.FirstOrDefault(File.Exists);
                        if (legacyPath != null)
                            settingsPaths.Add(legacyPath);
                    }
                }

                if (settingsPaths.Count == 0)
                    return false;

                foreach (string settingsPath in settingsPaths)
                foreach (string line in File.ReadAllLines(settingsPath))
                {
                    string[] parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length != 2)
                        continue;
                    int number;
                    int controlIndex;
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSize", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlButtonSizes[controlIndex] = Math.Max(20, Math.Min(100, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCorner", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlCornerPercents[controlIndex] = Math.Max(0, Math.Min(100, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSquareCornerRadius", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlSquareCornerRadii[controlIndex] = Math.Max(0, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIcon", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconPercents[controlIndex] = Math.Max(20, Math.Min(80, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconOffsetX", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconOffsetX[controlIndex] = Math.Max(-50, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconOffsetY", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconOffsetY[controlIndex] = Math.Max(-50, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconColorEnabled", out controlIndex) &&
                        bool.TryParse(parts[1], out bool iconColorEnabled))
                    {
                        _settings.PlayerControlIconColorEnabled[controlIndex] = iconColorEnabled;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconColor", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconColors[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlFaceColor", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlFaceColors[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlOnColor", out controlIndex, 6) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlOnColors[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSide", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        if (controlIndex < _settings.PlayerControlElementSides.Length)
                            _settings.PlayerControlElementSides[controlIndex] = Math.Max(0, Math.Min(2, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlVisible", out controlIndex, 24))
                    {
                        bool visible;
                        if (controlIndex < _settings.PlayerControlButtonVisible.Length &&
                            bool.TryParse(parts[1], out visible))
                            _settings.PlayerControlButtonVisible[controlIndex] = visible;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomExists", out controlIndex, 10))
                    {
                        bool customExists;
                        if (bool.TryParse(parts[1], out customExists))
                            _settings.CustomButtonExists[controlIndex] = customExists;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomType", out controlIndex, 10))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.CustomButtonActionTypes[controlIndex] = Math.Max(0, Math.Min(2, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomValue", out controlIndex, 10))
                    {
                        _settings.CustomButtonActionValues[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomName", out controlIndex, 10))
                    {
                        _settings.CustomButtonNames[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlElementOffsetX", out controlIndex, 36))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.PlayerControlElementOffsetX[controlIndex] = Math.Max(-300, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlElementOffsetY", out controlIndex, 36))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.PlayerControlElementOffsetY[controlIndex] = Math.Max(-300, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSpacerExists", out controlIndex, 10))
                    {
                        bool spacerExists;
                        if (bool.TryParse(parts[1], out spacerExists))
                            _settings.SpacerExists[controlIndex] = spacerExists;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSpacerWidth", out controlIndex, 10))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.SpacerWidths[controlIndex] = Math.Max(0, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlGap", out controlIndex, 36) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlElementSpacing[controlIndex] = Math.Max(0, Math.Min(80, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlOrder", out controlIndex, 36) &&
                        int.TryParse(parts[1], out number))
                    {
                        if (number >= 0 && number < _settings.PlayerControlElementOrder.Length)
                            _settings.PlayerControlElementOrder[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomIcon", out controlIndex, 24) &&
                        controlIndex < _settings.PlayerControlCustomIcons.Length)
                    {
                        _settings.PlayerControlCustomIcons[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlStateIcon", out controlIndex, 72))
                    {
                        _settings.PlayerControlStateCustomIcons[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarVisible", out controlIndex, 2))
                    {
                        bool visible;
                        if (bool.TryParse(parts[1], out visible))
                            _settings.IntegratedToolbarVisible[controlIndex] = visible;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarWidth", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarWidths[controlIndex] = Math.Max(80, Math.Min(360, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarHeight", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarHeights[controlIndex] = Math.Max(32, Math.Min(100, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarPedestalHorizontalGap", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarPedestalHorizontalGap[controlIndex] =
                            Math.Max(0, Math.Min(30, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarPedestalVerticalGap", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarPedestalVerticalGap[controlIndex] =
                            Math.Max(0, Math.Min(30, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarPedestalCornerRadius", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarPedestalCornerRadius[controlIndex] =
                            Math.Max(0, Math.Min(60, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedToolbarPedestalColorArgb", out controlIndex, 2) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedToolbarPedestalColorArgb[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedLoudnessLabel", out controlIndex, 6))
                    {
                        _settings.IntegratedLoudnessLabels[controlIndex] =
                            parts[1].Replace("\r", " ").Replace("\n", " ").Trim();
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "IntegratedLoudnessActiveColor", out controlIndex, 6) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.IntegratedLoudnessActiveColors[controlIndex] = number;
                        continue;
                    }
                    switch (parts[0])
                    {
                        case "LoggingEnabled": if (bool.TryParse(parts[1], out bool loggingOn)) { _settings.LoggingEnabled = loggingOn; PluginLog.Enabled = loggingOn; } break;
                        case "ShowPlayerControls": if (bool.TryParse(parts[1], out bool showPlayerControls)) _settings.ShowPlayerControls = showPlayerControls; break;
                        case "ShowVolumeSlider": if (bool.TryParse(parts[1], out bool showVolumeSlider)) _settings.ShowVolumeSlider = showVolumeSlider; break;
                        case "ShowPlaybackProgress": if (bool.TryParse(parts[1], out bool showPlaybackProgress)) _settings.ShowPlaybackProgress = showPlaybackProgress; break;
                        case "PlaybackProgressWidthPercent": if (int.TryParse(parts[1], out number)) _settings.PlaybackProgressWidthPercent = Math.Max(20, Math.Min(100, number)); break;
                        case "PlayerBarProgressSpacing": if (int.TryParse(parts[1], out number)) _settings.PlayerBarProgressSpacing = Math.Max(0, Math.Min(100, number)); break;
                        case "ProgressBarWidth": if (int.TryParse(parts[1], out number)) _settings.ProgressBarWidth = Math.Max(60, Math.Min(1200, number)); break;
                        case "PlayerControlArtworkPopupStyle": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupStyle = Math.Max(0, Math.Min(2, number)); break;
                        case "PlayerControlArtworkPopupNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupNeumorphDistance = Math.Max(2, Math.Min(30, number)); break;
                        case "PlayerControlArtworkPopupBorderWidth": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderWidth = Math.Max(0, Math.Min(80, number)); break;
                        case "PlayerControlArtworkPopupInsideWidth": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupInsideWidth = Math.Max(2, Math.Min(150, number)); break;
                        case "PlayerControlArtworkPopupInsideStrength": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupInsideStrength = Math.Max(10, Math.Min(100, number)); break;
                        case "PlayerControlArtworkPopupBorderTopArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderTopArgb = number; break;
                        case "PlayerControlArtworkPopupBorderBottomArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderBottomArgb = number; break;
                        case "PlayerControlArtworkPopupBorderMiddleEnabled": if (bool.TryParse(parts[1], out bool popupMiddleOnLoaded)) _settings.ArtworkPopupBorderMiddleEnabled = popupMiddleOnLoaded; break;
                        case "PlayerControlArtworkPopupBorderMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderMiddleArgb = number; break;
                        case "PlayerControlArtworkPopupOffsetX": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupOffsetX = Math.Max(-4000, Math.Min(4000, number)); break;
                        case "PlayerControlArtworkPopupOffsetY": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupOffsetY = Math.Max(-4000, Math.Min(4000, number)); break;
                        case "PlayerControlArtworkPopupCorner": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupCorner = Math.Max(0, Math.Min(600, number)); break;
                        case "IntegratedToolbarCornerRadius": if (int.TryParse(parts[1], out number)) _settings.IntegratedToolbarCornerRadius = Math.Max(0, Math.Min(40, number)); break;
                        case "IntegratedToolbarStyle": if (int.TryParse(parts[1], out number)) _settings.IntegratedToolbarStyle = Math.Max(-1, Math.Min(3, number)); break;
                        case "IntegratedToolbarNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.IntegratedToolbarNeumorphDistance = Math.Max(2, Math.Min(24, number)); break;
                        case "IntegratedToolbarNeumorphStrength": if (int.TryParse(parts[1], out number)) _settings.IntegratedToolbarNeumorphStrength = Math.Max(10, Math.Min(100, number)); break;
                        case "IntegratedOutputPresetGap": if (int.TryParse(parts[1], out number)) _settings.IntegratedOutputPresetGap = Math.Max(0, Math.Min(30, number)); break;
                        case "IntegratedOutputButtonWidthPercent": if (int.TryParse(parts[1], out number)) _settings.IntegratedOutputButtonWidthPercent = Math.Max(10, Math.Min(90, number)); break;
                        case "IntegratedLoudnessHorizontalGap": if (int.TryParse(parts[1], out number)) _settings.IntegratedLoudnessHorizontalGap = Math.Max(0, Math.Min(30, number)); break;
                        case "IntegratedLoudnessVerticalGap": if (int.TryParse(parts[1], out number)) _settings.IntegratedLoudnessVerticalGap = Math.Max(0, Math.Min(30, number)); break;
                        case "IntegratedToolbarIdleColorArgb": if (int.TryParse(parts[1], out number)) _settings.IntegratedToolbarIdleColorArgb = number; break;
                        case "IntegratedEqIconSize": if (int.TryParse(parts[1], out number)) _settings.IntegratedEqIconSize = Math.Max(20, Math.Min(80, number)); break;
                        case "IntegratedOutputIconStretchHorizontal": if (int.TryParse(parts[1], out number)) _settings.IntegratedOutputIconStretchHorizontal = Math.Max(25, Math.Min(200, number)); break;
                        case "IntegratedOutputIconStretchVertical": if (int.TryParse(parts[1], out number)) _settings.IntegratedOutputIconStretchVertical = Math.Max(25, Math.Min(200, number)); break;
                        case "IntegratedEqIconOffsetX": if (int.TryParse(parts[1], out number)) _settings.IntegratedEqIconOffsetX = Math.Max(-50, Math.Min(50, number)); break;
                        case "IntegratedEqIconOffsetY": if (int.TryParse(parts[1], out number)) _settings.IntegratedEqIconOffsetY = Math.Max(-50, Math.Min(50, number)); break;
                        case "IntegratedEqIconColorArgb": if (int.TryParse(parts[1], out number)) _settings.IntegratedEqIconColorArgb = number; break;
                        case "IntegratedEqActiveColorArgb": if (int.TryParse(parts[1], out number)) _settings.IntegratedEqActiveColorArgb = number; break;
                        case "IntegratedPresetsIconWidth": if (int.TryParse(parts[1], out number)) _settings.IntegratedPresetsIconWidth = Math.Max(10, Math.Min(100, number)); break;
                        case "IntegratedPresetsIconHeight": if (int.TryParse(parts[1], out number)) _settings.IntegratedPresetsIconHeight = Math.Max(10, Math.Min(100, number)); break;
                        case "IntegratedPresetsIconColorArgb": if (int.TryParse(parts[1], out number)) _settings.IntegratedPresetsIconColorArgb = number; break;
                        case "IntegratedLoudnessToggleTextSize": if (int.TryParse(parts[1], out number)) _settings.IntegratedLoudnessToggleTextSize = Math.Max(6, Math.Min(32, number)); break;
                        case "IntegratedLoudnessModeTextSize": if (int.TryParse(parts[1], out number)) _settings.IntegratedLoudnessModeTextSize = Math.Max(6, Math.Min(32, number)); break;
                        case "IntegratedLoudnessTextColorArgb": if (int.TryParse(parts[1], out number)) _settings.IntegratedLoudnessTextColorArgb = number; break;
                        case "ProgressBarTagOffsetY": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagOffsetY = Math.Max(-300, Math.Min(300, number)); break;
                        case "MiniDisplayCornerRadius": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayCornerRadius = Math.Max(0, Math.Min(200, number)); break;
                        case "MiniDisplayBorderStyle": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayBorderStyle = Math.Max(0, Math.Min(2, number)); break;
                        case "MiniDisplayBorderWidth": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayBorderWidth = Math.Max(0, Math.Min(30, number)); break;
                        case "MiniDisplayNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayNeumorphDistance = Math.Max(2, Math.Min(30, number)); break;
                        case "MiniDisplayBorderTopArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayBorderTopArgb = number; break;
                        case "MiniDisplayBorderBottomArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayBorderBottomArgb = number; break;
                        case "MiniDisplayBorderMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayBorderMiddleArgb = number; break;
                        case "MiniDisplayFillTopArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayFillTopArgb = number; break;
                        case "MiniDisplayFillBottomArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayFillBottomArgb = number; break;
                        case "MiniDisplayFillMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.MiniDisplayFillMiddleArgb = number; break;
                        case "MiniDisplayShowBorder": if (bool.TryParse(parts[1], out bool miniShowBorderLoaded)) _settings.MiniDisplayShowBorder = miniShowBorderLoaded; break;
                        case "MiniDisplayBorderMiddleEnabled": if (bool.TryParse(parts[1], out bool miniBorderMiddleEnabledLoaded)) _settings.MiniDisplayBorderMiddleEnabled = miniBorderMiddleEnabledLoaded; break;
                        case "MiniDisplayFillEnabled": if (bool.TryParse(parts[1], out bool miniFillEnabledLoaded)) _settings.MiniDisplayFillEnabled = miniFillEnabledLoaded; break;
                        case "MiniDisplayFillMiddleEnabled": if (bool.TryParse(parts[1], out bool miniFillMiddleEnabledLoaded)) _settings.MiniDisplayFillMiddleEnabled = miniFillMiddleEnabledLoaded; break;
                        case "ProgressBarTimesAbove": if (bool.TryParse(parts[1], out bool progressTimesAboveLoaded)) _settings.ProgressBarTimesAbove = progressTimesAboveLoaded; break;
                        case "ProgressBarTimeGap": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTimeGap = Math.Max(-20, Math.Min(80, number)); break;
                        case "ProgressBarMiniDisplay": if (bool.TryParse(parts[1], out bool progressMiniLoaded)) _settings.ProgressBarMiniDisplay = progressMiniLoaded; break;
                        case "ProgressBarMiniLength": if (int.TryParse(parts[1], out number)) _settings.ProgressBarMiniLength = Math.Max(100, Math.Min(300, number)); break;
                        case "RatingMiniDisplay": if (bool.TryParse(parts[1], out bool ratingMiniLoaded)) _settings.RatingMiniDisplay = ratingMiniLoaded; break;
                        case "ProgressBarMiniPadding": if (int.TryParse(parts[1], out number)) _settings.ProgressBarMiniPadding = Math.Max(0, Math.Min(80, number)); break;
                        case "PlayerControlPlayIconOffsetX": if (int.TryParse(parts[1], out number)) _settings.PlayIconOffsetX = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPlayIconOffsetY": if (int.TryParse(parts[1], out number)) _settings.PlayIconOffsetY = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPauseIconOffsetX": if (int.TryParse(parts[1], out number)) _settings.PauseIconOffsetX = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPauseIconOffsetY": if (int.TryParse(parts[1], out number)) _settings.PauseIconOffsetY = Math.Max(-60, Math.Min(60, number)); break;
                        case "ProgressBarNeumorphic": if (bool.TryParse(parts[1], out bool progressNeumorphic)) _settings.ProgressBarNeumorphic = progressNeumorphic; break;
                        case "PlayerControlVolumeThickness": if (int.TryParse(parts[1], out number)) _settings.VolumeSliderThickness = Math.Max(2, Math.Min(24, number)); break;
                        case "PlayerControlVolumeKnobColor": if (int.TryParse(parts[1], out number)) _settings.VolumeKnobColorArgb = number; break;
                        case "PlayerControlVolumeNeumorphic": if (bool.TryParse(parts[1], out bool volumeNeumorphic)) _settings.VolumeSliderNeumorphic = volumeNeumorphic; break;
                        case "PlayerControlArtworkPopupSize": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupSize = Math.Max(200, Math.Min(3000, number)); break;
                        case "ProgressBarTagInsetLeft": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagInsetLeft = Math.Max(0, Math.Min(600, number)); break;
                        case "ProgressBarTagInsetRight": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagInsetRight = Math.Max(0, Math.Min(600, number)); break;
                        case "ProgressBarShowTags": if (bool.TryParse(parts[1], out bool progressShowTags)) _settings.ProgressBarShowTags = progressShowTags; break;
                        case "ProgressBarTagPreset": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagPreset = Math.Max(0, Math.Min(5, number)); break;
                        case "ProgressBarTagFontSize": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagFontSize = Math.Max(8, Math.Min(48, number)); break;
                        case "ProgressBarTagGap": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagGap = Math.Max(-40, Math.Min(40, number)); break;
                        case "ProgressBarTagColorArgb": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagColorArgb = number; break;
                        case "ProgressBarThickness": if (int.TryParse(parts[1], out number)) _settings.ProgressBarThickness = Math.Max(2, Math.Min(24, number)); break;
                        case "PlaybackTimeFontSize": if (int.TryParse(parts[1], out number)) _settings.PlaybackTimeFontSize = Math.Max(8, Math.Min(32, number)); break;
                        case "ShowRemainingTime": if (bool.TryParse(parts[1], out bool showRemainingTime)) _settings.ShowRemainingTime = showRemainingTime; break;
                        case "PlayerControlButtonSize":
                            if (int.TryParse(parts[1], out number))
                                for (int i = 0; i < _settings.PlayerControlButtonSizes.Length; i++)
                                    _settings.PlayerControlButtonSizes[i] = Math.Max(20, Math.Min(100, number));
                            break;
                        case "PlayerControlSpacing":
                            if (int.TryParse(parts[1], out number))
                            {
                                _settings.PlayerControlSpacing = Math.Max(0, Math.Min(60, number));
                                for (int i = 0; i < _settings.PlayerControlElementSpacing.Length; i++)
                                    _settings.PlayerControlElementSpacing[i] = _settings.PlayerControlSpacing;
                            }
                            break;
                        case "PlayerControlVolumeWidth": if (int.TryParse(parts[1], out number)) _settings.PlayerControlVolumeWidth = Math.Max(60, Math.Min(400, number)); break;
                        case "PlayerControlsHorizontalOffset": if (int.TryParse(parts[1], out number)) _settings.PlayerControlsHorizontalOffset = Math.Max(-600, Math.Min(600, number)); break;
                        case "PlayerControlsVerticalOffset": if (int.TryParse(parts[1], out number)) _settings.PlayerControlsVerticalOffset = Math.Max(-150, Math.Min(150, number)); break;
                        case "PlayerBarButtonStyle": if (int.TryParse(parts[1], out number)) _settings.PlayerBarButtonStyle = Math.Max(0, Math.Min(2, number)); break;
                        case "PlayerBarIconRoundness": if (int.TryParse(parts[1], out number)) _settings.PlayerBarIconRoundness = Math.Max(0, Math.Min(100, number)); break;
                        case "PlayerBarNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.PlayerBarNeumorphDistance = Math.Max(2, Math.Min(20, number)); break;
                        case "PlayerBarNeumorphStrength": if (int.TryParse(parts[1], out number)) _settings.PlayerBarNeumorphStrength = Math.Max(10, Math.Min(100, number)); break;
                        case "WaveformSource": break; // removed setting; ignored in old profiles
                        case "ShowRating": if (bool.TryParse(parts[1], out bool showRating)) _settings.ShowRating = showRating; break;
                        case "TrackInfoTag":
                            if (int.TryParse(parts[1], out number) &&
                                Array.Exists(CreateTrackInfoTagOptions(), option => option.Value == number))
                                _settings.TrackInfoTag = number;
                            break;
                        case "TrackInfoTags": _settings.TrackInfoTags = parts[1]; break;
                        case "BackgroundTopArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundTopArgb = number; break;
                        case "BackgroundBottomArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundBottomArgb = number; break;
                        case "BackgroundMiddleEnabled": if (bool.TryParse(parts[1], out bool backgroundMiddleEnabled)) _settings.BackgroundMiddleEnabled = backgroundMiddleEnabled; break;
                        case "BackgroundMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundMiddleArgb = number; break;
                        case "RatingStarSize": if (int.TryParse(parts[1], out number)) _settings.RatingStarSize = Math.Max(8, Math.Min(100, number)); break;
                        case "RatingOffsetX": if (int.TryParse(parts[1], out number)) _settings.RatingOffsetX = Math.Max(-1200, Math.Min(1200, number)); break;
                        case "RatingOffsetY": if (int.TryParse(parts[1], out number)) _settings.RatingOffsetY = Math.Max(-600, Math.Min(600, number)); break;
                        case "RatingFilledArgb": if (int.TryParse(parts[1], out number)) _settings.RatingFilledArgb = number; break;
                        case "RatingEmptyArgb": if (int.TryParse(parts[1], out number)) _settings.RatingEmptyArgb = number; break;
                        case "RotateRating180": if (bool.TryParse(parts[1], out bool rotateRating180)) _settings.RotateRating180 = rotateRating180; break;
                        case "SettingsWindowX": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowX = number; break;
                        case "SettingsWindowY": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowY = number; break;
                        case "SettingsWindowWidth": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowWidth = Math.Max(700, Math.Min(3000, number)); break;
                        case "SettingsWindowHeight": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowHeight = Math.Max(500, Math.Min(2000, number)); break;
                    }
                }
                int[] order = _settings.PlayerControlElementOrder;
                if (order.Length != 36 || order.Distinct().Count() != 36 ||
                    order.Any(item => item < 0 || item >= 36))
                    _settings.PlayerControlElementOrder = Enumerable.Range(0, 36).ToArray();
                return true;
            }
            catch (Exception ex)
            {
                TracePluginError("load settings", ex);
                return false;
            }
        }


        private static bool TryParseIndexedSetting(string setting, string prefix, out int index,
            int itemCount = 23)
        {
            index = -1;
            if (!setting.StartsWith(prefix, StringComparison.Ordinal) ||
                !int.TryParse(setting.Substring(prefix.Length), NumberStyles.None,
                    CultureInfo.InvariantCulture, out index))
                return false;
            return index >= 0 && index < itemCount;
        }

        private bool SaveSettings()
        {
            if (string.IsNullOrWhiteSpace(_settingsFilePath))
            {
                TracePluginMessage("settings could not be saved because the settings file path is unavailable");
                return false;
            }
            string[] lines = new[] {
                "LoggingEnabled=" + _settings.LoggingEnabled.ToString(CultureInfo.InvariantCulture),
                "ShowPlayerControls=" + _settings.ShowPlayerControls.ToString(CultureInfo.InvariantCulture),
                "ShowVolumeSlider=" + _settings.ShowVolumeSlider.ToString(CultureInfo.InvariantCulture),
                "ShowPlaybackProgress=" + _settings.ShowPlaybackProgress.ToString(CultureInfo.InvariantCulture),
                "PlaybackProgressWidthPercent=" + _settings.PlaybackProgressWidthPercent.ToString(CultureInfo.InvariantCulture),
                "PlayerBarProgressSpacing=" + _settings.PlayerBarProgressSpacing.ToString(CultureInfo.InvariantCulture),
                "ProgressBarWidth=" + _settings.ProgressBarWidth.ToString(CultureInfo.InvariantCulture),
                "ProgressBarThickness=" + _settings.ProgressBarThickness.ToString(CultureInfo.InvariantCulture),
                "PlaybackTimeFontSize=" + _settings.PlaybackTimeFontSize.ToString(CultureInfo.InvariantCulture),
                "ShowRemainingTime=" + _settings.ShowRemainingTime.ToString(CultureInfo.InvariantCulture),
                "BackgroundTopArgb=" + _settings.BackgroundTopArgb.ToString(CultureInfo.InvariantCulture),
                "BackgroundBottomArgb=" + _settings.BackgroundBottomArgb.ToString(CultureInfo.InvariantCulture),
                "BackgroundMiddleEnabled=" + _settings.BackgroundMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "BackgroundMiddleArgb=" + _settings.BackgroundMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "TrackInfoTag=" + _settings.TrackInfoTag.ToString(CultureInfo.InvariantCulture),
                "TrackInfoTags=" + _settings.TrackInfoTags,
                "PlayerControlSpacing=" + _settings.PlayerControlSpacing.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeWidth=" + _settings.PlayerControlVolumeWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlsHorizontalOffset=" + _settings.PlayerControlsHorizontalOffset.ToString(CultureInfo.InvariantCulture),
                "PlayerControlsVerticalOffset=" + _settings.PlayerControlsVerticalOffset.ToString(CultureInfo.InvariantCulture),
                "PlayerBarButtonStyle=" + _settings.PlayerBarButtonStyle.ToString(CultureInfo.InvariantCulture),
                "PlayerBarNeumorphDistance=" + _settings.PlayerBarNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "PlayerBarIconRoundness=" + _settings.PlayerBarIconRoundness.ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor0=" + _settings.PlayerControlOnColors[0].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor1=" + _settings.PlayerControlOnColors[1].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor2=" + _settings.PlayerControlOnColors[2].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor3=" + _settings.PlayerControlOnColors[3].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor4=" + _settings.PlayerControlOnColors[4].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor5=" + _settings.PlayerControlOnColors[5].ToString(CultureInfo.InvariantCulture),
                "PlayerBarNeumorphStrength=" + _settings.PlayerBarNeumorphStrength.ToString(CultureInfo.InvariantCulture),
                "IntegratedToolbarCornerRadius=" + _settings.IntegratedToolbarCornerRadius.ToString(CultureInfo.InvariantCulture),
                "IntegratedToolbarStyle=" + _settings.IntegratedToolbarStyle.ToString(CultureInfo.InvariantCulture),
                "IntegratedToolbarNeumorphDistance=" + _settings.IntegratedToolbarNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "IntegratedToolbarNeumorphStrength=" + _settings.IntegratedToolbarNeumorphStrength.ToString(CultureInfo.InvariantCulture),
                "IntegratedOutputPresetGap=" + _settings.IntegratedOutputPresetGap.ToString(CultureInfo.InvariantCulture),
                "IntegratedOutputButtonWidthPercent=" + _settings.IntegratedOutputButtonWidthPercent.ToString(CultureInfo.InvariantCulture),
                "IntegratedLoudnessHorizontalGap=" + _settings.IntegratedLoudnessHorizontalGap.ToString(CultureInfo.InvariantCulture),
                "IntegratedLoudnessVerticalGap=" + _settings.IntegratedLoudnessVerticalGap.ToString(CultureInfo.InvariantCulture),
                "IntegratedToolbarIdleColorArgb=" + _settings.IntegratedToolbarIdleColorArgb.ToString(CultureInfo.InvariantCulture),
                "IntegratedEqIconSize=" + _settings.IntegratedEqIconSize.ToString(CultureInfo.InvariantCulture),
                "IntegratedOutputIconStretchHorizontal=" + _settings.IntegratedOutputIconStretchHorizontal.ToString(CultureInfo.InvariantCulture),
                "IntegratedOutputIconStretchVertical=" + _settings.IntegratedOutputIconStretchVertical.ToString(CultureInfo.InvariantCulture),
                "IntegratedEqIconOffsetX=" + _settings.IntegratedEqIconOffsetX.ToString(CultureInfo.InvariantCulture),
                "IntegratedEqIconOffsetY=" + _settings.IntegratedEqIconOffsetY.ToString(CultureInfo.InvariantCulture),
                "IntegratedEqIconColorArgb=" + _settings.IntegratedEqIconColorArgb.ToString(CultureInfo.InvariantCulture),
                "IntegratedEqActiveColorArgb=" + _settings.IntegratedEqActiveColorArgb.ToString(CultureInfo.InvariantCulture),
                "IntegratedPresetsIconWidth=" + _settings.IntegratedPresetsIconWidth.ToString(CultureInfo.InvariantCulture),
                "IntegratedPresetsIconHeight=" + _settings.IntegratedPresetsIconHeight.ToString(CultureInfo.InvariantCulture),
                "IntegratedPresetsIconColorArgb=" + _settings.IntegratedPresetsIconColorArgb.ToString(CultureInfo.InvariantCulture),
                "IntegratedLoudnessToggleTextSize=" + _settings.IntegratedLoudnessToggleTextSize.ToString(CultureInfo.InvariantCulture),
                "IntegratedLoudnessModeTextSize=" + _settings.IntegratedLoudnessModeTextSize.ToString(CultureInfo.InvariantCulture),
                "IntegratedLoudnessTextColorArgb=" + _settings.IntegratedLoudnessTextColorArgb.ToString(CultureInfo.InvariantCulture),
                "ShowRating=" + _settings.ShowRating.ToString(CultureInfo.InvariantCulture),
                "RatingStarSize=" + _settings.RatingStarSize.ToString(CultureInfo.InvariantCulture),
                "RatingOffsetX=" + _settings.RatingOffsetX.ToString(CultureInfo.InvariantCulture),
                "RatingOffsetY=" + _settings.RatingOffsetY.ToString(CultureInfo.InvariantCulture),
                "RatingFilledArgb=" + _settings.RatingFilledArgb.ToString(CultureInfo.InvariantCulture),
                "RatingEmptyArgb=" + _settings.RatingEmptyArgb.ToString(CultureInfo.InvariantCulture),
                "RotateRating180=" + _settings.RotateRating180.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowX=" + _settings.SettingsWindowX.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowY=" + _settings.SettingsWindowY.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowWidth=" + _settings.SettingsWindowWidth.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowHeight=" + _settings.SettingsWindowHeight.ToString(CultureInfo.InvariantCulture)
            };
            for (int i = 0; i < _settings.PlayerControlButtonSizes.Length; i++)
            {
                string[] indexedLines = {
                    "PlayerControlSize" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlButtonSizes[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlFaceColor" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlFaceColors[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCorner" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlCornerPercents[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSquareCornerRadius" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlSquareCornerRadii[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconPercents[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconOffsetX" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconOffsetX[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconOffsetY" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconOffsetY[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconColorEnabled" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconColorEnabled[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconColor" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconColors[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSide" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSides[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlGap" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSpacing[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlOrder" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOrder[i].ToString(CultureInfo.InvariantCulture)
                };
                if (i < _settings.PlayerControlButtonVisible.Length)
                    indexedLines = indexedLines.Concat(new[] {
                        "PlayerControlVisible" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                            _settings.PlayerControlButtonVisible[i].ToString(CultureInfo.InvariantCulture)
                    }).ToArray();
                if (i < _settings.PlayerControlCustomIcons.Length)
                    indexedLines = indexedLines.Concat(new[] {
                        "PlayerControlCustomIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                            _settings.PlayerControlCustomIcons[i]
                    }).ToArray();
                lines = lines.Concat(indexedLines).ToArray();
            }
            // The loop above covers 0..22. Element 23 (last custom button) only has these slots:
            lines = lines.Concat(new[]
            {
                "PlayerControlGap23=" + _settings.PlayerControlElementSpacing[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOrder23=" + _settings.PlayerControlElementOrder[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlVisible23=" + _settings.PlayerControlButtonVisible[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlCustomIcon23=" + _settings.PlayerControlCustomIcons[23],
                "ProgressBarShowTags=" + _settings.ProgressBarShowTags.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagPreset=" + _settings.ProgressBarTagPreset.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagFontSize=" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagGap=" + _settings.ProgressBarTagGap.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagColorArgb=" + _settings.ProgressBarTagColorArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupSize=" + _settings.ArtworkPopupSize.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupOffsetX=" + _settings.ArtworkPopupOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupOffsetY=" + _settings.ArtworkPopupOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupCorner=" + _settings.ArtworkPopupCorner.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupStyle=" + _settings.ArtworkPopupStyle.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupNeumorphDistance=" + _settings.ArtworkPopupNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupInsideWidth=" + _settings.ArtworkPopupInsideWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupInsideStrength=" + _settings.ArtworkPopupInsideStrength.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderWidth=" + _settings.ArtworkPopupBorderWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderTopArgb=" + _settings.ArtworkPopupBorderTopArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderBottomArgb=" + _settings.ArtworkPopupBorderBottomArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderMiddleEnabled=" + _settings.ArtworkPopupBorderMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderMiddleArgb=" + _settings.ArtworkPopupBorderMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "ProgressBarNeumorphic=" + _settings.ProgressBarNeumorphic.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayCornerRadius=" + _settings.MiniDisplayCornerRadius.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderStyle=" + _settings.MiniDisplayBorderStyle.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderWidth=" + _settings.MiniDisplayBorderWidth.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayNeumorphDistance=" + _settings.MiniDisplayNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderTopArgb=" + _settings.MiniDisplayBorderTopArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderBottomArgb=" + _settings.MiniDisplayBorderBottomArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderMiddleArgb=" + _settings.MiniDisplayBorderMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayFillTopArgb=" + _settings.MiniDisplayFillTopArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayFillBottomArgb=" + _settings.MiniDisplayFillBottomArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayFillMiddleArgb=" + _settings.MiniDisplayFillMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayShowBorder=" + _settings.MiniDisplayShowBorder.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayBorderMiddleEnabled=" + _settings.MiniDisplayBorderMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayFillEnabled=" + _settings.MiniDisplayFillEnabled.ToString(CultureInfo.InvariantCulture),
                "MiniDisplayFillMiddleEnabled=" + _settings.MiniDisplayFillMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTimesAbove=" + _settings.ProgressBarTimesAbove.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTimeGap=" + _settings.ProgressBarTimeGap.ToString(CultureInfo.InvariantCulture),
                "ProgressBarMiniDisplay=" + _settings.ProgressBarMiniDisplay.ToString(CultureInfo.InvariantCulture),
                "ProgressBarMiniLength=" + _settings.ProgressBarMiniLength.ToString(CultureInfo.InvariantCulture),
                "RatingMiniDisplay=" + _settings.RatingMiniDisplay.ToString(CultureInfo.InvariantCulture),
                "ProgressBarMiniPadding=" + _settings.ProgressBarMiniPadding.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPlayIconOffsetX=" + _settings.PlayIconOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPlayIconOffsetY=" + _settings.PlayIconOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPauseIconOffsetX=" + _settings.PauseIconOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPauseIconOffsetY=" + _settings.PauseIconOffsetY.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagOffsetY=" + _settings.ProgressBarTagOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeThickness=" + _settings.VolumeSliderThickness.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeNeumorphic=" + _settings.VolumeSliderNeumorphic.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeKnobColor=" + _settings.VolumeKnobColorArgb.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagInsetLeft=" + _settings.ProgressBarTagInsetLeft.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagInsetRight=" + _settings.ProgressBarTagInsetRight.ToString(CultureInfo.InvariantCulture)
            }).ToArray();
            for (int oi = 0; oi < 36; oi++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlElementOffsetY" + oi.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOffsetY[oi].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlElementOffsetX" + oi.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOffsetX[oi].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            for (int sp = 0; sp < 10; sp++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlSpacerExists" + sp.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.SpacerExists[sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSpacerWidth" + sp.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.SpacerWidths[sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlGap" + (24 + sp).ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSpacing[24 + sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlOrder" + (24 + sp).ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOrder[24 + sp].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            for (int toolbar = 0; toolbar < 2; toolbar++)
            {
                int element = 34 + toolbar;
                lines = lines.Concat(new[]
                {
                    "IntegratedToolbarVisible" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarVisible[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarWidth" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarWidths[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarHeight" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarHeights[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarPedestalHorizontalGap" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarPedestalHorizontalGap[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarPedestalVerticalGap" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarPedestalVerticalGap[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarPedestalCornerRadius" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarPedestalCornerRadius[toolbar].ToString(CultureInfo.InvariantCulture),
                    "IntegratedToolbarPedestalColorArgb" + toolbar.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedToolbarPedestalColorArgb[toolbar].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlGap" + element.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSpacing[element].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlOrder" + element.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOrder[element].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            }
            for (int mode = 0; mode < 6; mode++)
            {
                string label = (_settings.IntegratedLoudnessLabels[mode] ?? string.Empty)
                    .Replace("\r", " ").Replace("\n", " ");
                lines = lines.Concat(new[]
                {
                    "IntegratedLoudnessLabel" + mode.ToString(CultureInfo.InvariantCulture) + "=" + label,
                    "IntegratedLoudnessActiveColor" + mode.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.IntegratedLoudnessActiveColors[mode].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            }
            for (int c = 0; c < 10; c++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlCustomExists" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.CustomButtonExists[c].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCustomType" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.CustomButtonActionTypes[c].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCustomValue" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        (_settings.CustomButtonActionValues[c] ?? string.Empty).Replace("\r", " ").Replace("\n", " "),
                    "PlayerControlCustomName" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        (_settings.CustomButtonNames[c] ?? string.Empty).Replace("\r", " ").Replace("\n", " ")
                }).ToArray();
            for (int i = 0; i < _settings.PlayerControlStateCustomIcons.Length; i++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlStateIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlStateCustomIcons[i]
                }).ToArray();
            List<KeyValuePair<string, string>> pendingFiles = new List<KeyValuePair<string, string>>();
            try
            {
                if (string.IsNullOrWhiteSpace(_settingsDirectory))
                    throw new InvalidOperationException("The plugin settings directory is unavailable.");
                Directory.CreateDirectory(_settingsDirectory);
                foreach (string category in new[] { "Display", "Player", "Text", "Window" })
                {
                    string[] categoryLines = lines.Where(line =>
                    {
                        int separator = line.IndexOf('=');
                        return separator > 0 && GetSettingsCategory(line.Substring(0, separator)) == category;
                    }).ToArray();
                    string path = Path.Combine(_settingsDirectory, category + ".settings");
                    string temporaryPath = path + ".tmp";
                    pendingFiles.Add(new KeyValuePair<string, string>(temporaryPath, path));
                    File.WriteAllLines(temporaryPath, categoryLines);
                }
                foreach (KeyValuePair<string, string> file in pendingFiles)
                {
                    if (File.Exists(file.Value))
                        File.Replace(file.Key, file.Value, null);
                    else
                        File.Move(file.Key, file.Value);
                }
                _settingsFilePath = _settingsDirectory;
                return true;
            }
            catch (Exception ex)
            {
                TracePluginError("save settings", ex);
                return false;
            }
            finally
            {
                foreach (KeyValuePair<string, string> file in pendingFiles)
                    if (File.Exists(file.Key))
                    {
                        try { File.Delete(file.Key); }
                        catch (Exception ex) { TracePluginError("clean temporary settings file", ex); }
                    }
            }
        }

        private static string GetSettingsCategory(string key)
        {
            if (key.StartsWith("PlayerControl", StringComparison.Ordinal) ||
                key.StartsWith("PlayerBar", StringComparison.Ordinal) ||
                key.StartsWith("Playback", StringComparison.Ordinal) ||
                key.StartsWith("ProgressBar", StringComparison.Ordinal) ||
                key.StartsWith("Rating", StringComparison.Ordinal) ||
                key == "ShowPlayerControls" || key == "ShowVolumeSlider" ||
                key == "ShowPlaybackProgress" || key == "ShowRemainingTime" ||
                key == "ShowRating" || key == "RotateRating180" ||
                key == "PlayerControlsHorizontalOffset" || key == "PlayerControlsVerticalOffset")
                return "Player";
            if (key.StartsWith("Lyrics", StringComparison.Ordinal) ||
                key.StartsWith("TrackInfo", StringComparison.Ordinal) ||
                key.StartsWith("VirtualTag", StringComparison.Ordinal) ||
                key == "ShowLyrics" || key == "ShowTrackInfo" || key == "ShowVirtualTag" ||
                key == "ShowPreviousLyricsLine" || key == "ShowNextLyricsLine")
                return "Text";
            if (key.StartsWith("SettingsWindow", StringComparison.Ordinal))
                return "Window";
            return "Display";
        }

        private void SaveSettingsAs(IWin32Window owner)
        {
            if (!SaveSettings())
            {
                MessageBox.Show(owner, "The current settings could not be saved.",
                    "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string profilesDirectory = Path.Combine(_settingsDirectory, "Profiles");
            Directory.CreateDirectory(profilesDirectory);
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Save settings profile",
                Filter = "PlayerBarInMainPlayer profile (*.profile)|*.profile",
                DefaultExt = "profile",
                AddExtension = true,
                OverwritePrompt = true,
                InitialDirectory = profilesDirectory,
                FileName = "My settings.profile"
            })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                    return;
                string profileName = Path.GetFileNameWithoutExtension(dialog.FileName);
                if (string.IsNullOrWhiteSpace(profileName) ||
                    profileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    MessageBox.Show(owner, "Enter a valid settings profile name.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string profileDirectory = Path.Combine(profilesDirectory, profileName);
                try
                {
                    Directory.CreateDirectory(profileDirectory);
                    foreach (string fileName in new[]
                    {
                        "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                    })
                    {
                        string source = Path.Combine(_settingsDirectory, fileName);
                        if (!File.Exists(source))
                            throw new FileNotFoundException("The active settings file is missing.", source);
                        string destination = Path.Combine(profileDirectory, fileName);
                        string temporary = destination + ".tmp";
                        File.Copy(source, temporary, true);
                        if (File.Exists(destination))
                            File.Replace(temporary, destination, null);
                        else
                            File.Move(temporary, destination);
                    }
                    string markerPath = Path.Combine(profilesDirectory, profileName + ".profile");
                    File.WriteAllText(markerPath, "PlayerBarInMainPlayer settings profile");
                    MessageBox.Show(owner, "Settings profile saved as \"" + profileName + "\".",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    TracePluginError("save named settings profile", ex);
                    MessageBox.Show(owner, "The settings profile could not be saved. Check the MusicBee log.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

    internal sealed class GradientTheaterPanel : Panel
    {
        private static readonly Color DefaultBackground = Color.FromArgb(204, 204, 204);
        private static readonly int[] PlayerControlSettingIndices =
            { 0, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, -1, -1, -1, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 };
        private static readonly string[] PlayerControlNames =
        {
            "Previous track", "Play / pause", "Stop", "Next track", "Mute",
            "Equaliser", "Last.fm scrobbling", "Shuffle / Auto-DJ", "Repeat",
            "Mini player", "Large album art"
        };

        /// <summary>Real buttons in the player bar: all of 0-10 except the retired mini player, and the ten custom buttons.</summary>
        private static bool IsPlayerButtonElement(int element)
        {
            return (element >= 0 && element <= 8) || (element >= 14 && element < 24);
        }

        private static bool IsSpacerElement(int element)
        {
            return element >= 24 && element < 34;
        }

        private bool IsPlayerButtonShown(int element)
        {
            return IsPlayerButtonElement(element) && _settings.PlayerControlButtonVisible[element] &&
                (element < 14 || _settings.CustomButtonExists[element - 14]);
        }
        private readonly Plugin.MusicBeeApiInterface _api;
        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Image> _customButtonIconCache =
            new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _customButtonIconFailures =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private string _artworkPath;
        private Image _embeddedArtwork;
        private string _trackUrl;
        private float _ratingStars;
        private bool _showRating = true;
        private GradientTheaterSettings _settings = new GradientTheaterSettings();
        private float _scale = 1f;
        private readonly RectangleF[] _playerControlBounds = new RectangleF[36];
        private readonly RectangleF[] _outputEqSideBounds = new RectangleF[2];
        private readonly RectangleF[] _loudnessCellBounds = new RectangleF[5];
        private int _lastProgressSecond = -1;
        private string _progressTagText = string.Empty;
        private Color _neumorphFaceColor = Color.Empty;   // raised face tint (toggle buttons that are on), Empty = none
        private bool _neumorphShadowsOnly;   // raised: draw only the outer shadows, not the face
        private int _neumorphStrengthOverride = -1;   // % used instead of the player button strength, -1 = none
        private readonly System.Windows.Forms.Timer _tagMarqueeTimer =
            new System.Windows.Forms.Timer { Interval = 33 };
        private RectangleF _tagMarqueeBounds;
        private string _tagMarqueeKey;
        private DateTime _tagMarqueeStartedAt;
        private bool _tagMarqueeSeen;
        private string _tagWidthKey;
        private float _tagWidthCached;
        private RectangleF _volumeSliderBounds;
        private RectangleF _playerRatingBounds;
        private RectangleF _progressBarBounds;
        private RectangleF _elapsedTimeBounds;
        private RectangleF _durationTimeBounds;
        private int _pressedPlayerControl = -1;
        private int _hoveredPlayerControl = -1;
        private int _pressedLoudnessCell = -1;
        private int _hoveredLoudnessCell = -1;
        private readonly ToolTip _buttonToolTip = new ToolTip
        {
            InitialDelay = 1000,
            ReshowDelay = 400,
            AutoPopDelay = 6000,
            ShowAlways = true
        };

        private string PlayerButtonToolTipText(int action)
        {
            if (action == 34)
                return "Output device and equaliser preset. Click either side to advance; scroll over a side to cycle it; right-click for pairing and device settings.";
            if (action == 35)
                return "Loudness presets. Click a mode to apply it; right-click for pairing settings.";
            if (action >= 14 && action < 24)
            {
                int c = action - 14;
                string name = _settings.CustomButtonNames[c];
                if (!string.IsNullOrWhiteSpace(name))
                    return name.Trim();
                string value = _settings.CustomButtonActionValues[c];
                return string.IsNullOrWhiteSpace(value) || _settings.CustomButtonActionTypes[c] != 1
                    ? "Custom button (not set up yet)" : value;
            }
            return PlayerButtonToolTip(action);
        }

        /// <summary>Info text for the buttons whose purpose is not obvious. Play, skip, stop and mute have none.</summary>
        private static string PlayerButtonToolTip(int action)
        {
            switch (action)
            {
                case 5: return "Equaliser on / off";
                case 6: return "Last.fm scrobbling on / off";
                case 7: return "Shuffle / Auto-DJ: click to switch mode";
                case 8: return "Repeat: click to change the repeat mode";
                case 9: return "Switch to the mini player";
                case 10: return "Show the large album art";
                default: return null;
            }
        }
        private bool _draggingVolume;
        private bool _volumeApiUnavailableLogged;
        private bool _muteApiUnavailableLogged;
        private bool _muted;
        private bool _volumeApiUsesUnitRange;
        private bool _volumeApiRangeKnown;
        private bool _equaliserEnabled;
        private bool _scrobbleEnabled;
        private bool _shuffleEnabled;
        private bool _autoDjEnabled;
        private Plugin.RepeatMode _repeatMode;
        private bool _showRemainingTime;
        private Form _artworkPopup;
        private float _volumeLevel = 50f;
        // mute: the knob slides to 0 when muted and back to the real volume when unmuted
        private bool _volumeMutedSeen;
        private bool _volumeSlideActive;
        private float _volumeSlideFrom;
        private DateTime _volumeSlideStart;
        private readonly System.Windows.Forms.Timer _volumeSlideTimer =
            new System.Windows.Forms.Timer { Interval = 16 };
        private DateTime _volumeSetUntil = DateTime.MinValue;
        private string _trackInfo = string.Empty;
        public Action SettingsRequested { get; set; }
        public Func<string> OutputDeviceText { get; set; }
        public Action<int> OutputDeviceCycle { get; set; }
        public Func<string> OutputDeviceIconPath { get; set; }
        public Func<string> EqualiserText { get; set; }
        public Action<int> EqualiserCycle { get; set; }
        public Func<string> EqualiserIconPath { get; set; }
        public Func<int> LoudnessMode { get; set; }
        public Action<int> LoudnessSelectMode { get; set; }
        public Action LoudnessToggle { get; set; }
        public Action<int> LoudnessCycle { get; set; }
        public Action<bool> TimeDisplayModeChanged { get; set; }
        /// <summary>Called when the pop-up was resized with the mouse wheel or moved by dragging: size, offset X, offset Y.</summary>
        public Action<int, int, int> ArtworkPopupChanged { get; set; }

        public GradientTheaterPanel(Plugin.MusicBeeApiInterface api)
        {
            _api = api;
            BackColor = DefaultBackground;
            DoubleBuffered = true;
            Padding = Padding.Empty;
            BorderStyle = BorderStyle.None;
            ContextMenuStrip = null;
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            MouseClick += HandleMouseClick;
            MouseMove += HandleMouseMove;
            MouseDown += HandleMouseDown;
            MouseUp += HandleMouseUp;
            MouseEnter += delegate { Focus(); };
            MouseLeave += delegate
            {
                if (_hoveredPlayerControl >= 0)
                {
                    _hoveredPlayerControl = -1;
                    _hoveredLoudnessCell = -1;
                    _buttonToolTip.SetToolTip(this, string.Empty);
                    Invalidate();
                }
                Cursor = Cursors.Default;
            };
            _tagMarqueeTimer.Tick += delegate { InvalidateTagMarquee(); };
            _volumeSlideTimer.Tick += delegate
            {
                if (!_volumeSlideActive)
                {
                    _volumeSlideTimer.Stop();
                    return;
                }
                if (_volumeSliderBounds.Width > 0f)
                    Invalidate(Rectangle.Ceiling(new RectangleF(_volumeSliderBounds.X * _scale - 4f,
                        _volumeSliderBounds.Y * _scale - 4f, _volumeSliderBounds.Width * _scale + 8f,
                        _volumeSliderBounds.Height * _scale + 8f)));
                else
                    Invalidate();
            };
            RefreshVolume();
        }

        /// <summary>Repaints only the progress area when the displayed second changes.</summary>
        public void UpdateProgress()
        {
            if (IsDisposed || !IsHandleCreated || !Visible || _scale <= 0f)
                return;

            int duration = 0, position = 0;
            try
            {
                if (_api.NowPlaying_GetDuration != null) duration = _api.NowPlaying_GetDuration();
                if (_api.Player_GetPosition != null) position = _api.Player_GetPosition();
            }
            catch { return; }
            duration = Math.Max(0, duration);
            position = Math.Max(0, Math.Min(duration, position));

            // Time labels + progress bar: only when the displayed second changes.
            int second = position / 1000;
            if (second != _lastProgressSecond)
            {
                _lastProgressSecond = second;
                if (!_progressBarBounds.IsEmpty)
                {
                    RectangleF union = RectangleF.Union(RectangleF.Union(_elapsedTimeBounds, _durationTimeBounds),
                        _progressBarBounds);
                    Rectangle area = Rectangle.Ceiling(new RectangleF(union.X * _scale, union.Y * _scale,
                        union.Width * _scale, union.Height * _scale));
                    area.Inflate(2, 2);
                    Invalidate(area);
                }
            }

        }


        public void RefreshTrack(bool refreshArtwork = false)
        {
            if (IsHandleCreated && InvokeRequired)
            {
                try { BeginInvoke(new Action(() => RefreshTrack(refreshArtwork))); } catch (InvalidOperationException) { }
                return;
            }

            string url = null;
            try { url = _api.NowPlaying_GetFileUrl(); } catch { }
            bool newTrack = url != _trackUrl;
            _trackUrl = url;

            if (newTrack)
            {
                _artworkPath = null;
                ClearArtworkCache();
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
            }
            if (newTrack || refreshArtwork)
            {
                _artworkPath = GetArtworkPath();
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
                if (string.IsNullOrEmpty(_artworkPath))
                    _embeddedArtwork = GetEmbeddedArtwork();
            }
            try
            {
                _ratingStars = ParseRating(_api.NowPlaying_GetFileTag(Plugin.MetaDataType.Rating));
            }
            catch (Exception ex)
            {
                _ratingStars = 0f;
                TraceArtworkError("read rating", ex);
            }
            RefreshTrackInfo();
            Invalidate();
        }

        public void SetSettings(GradientTheaterSettings settings)
        {
            _settings = settings;
            _settings.ShowPlayerControls = true;
            _showRating = settings.ShowRating;
            _showRemainingTime = settings.ShowRemainingTime;
            RefreshTrackInfo();
            Invalidate();
        }

        public void ApplySettings(GradientTheaterSettings settings)
        {
            _settings = settings;
            _settings.ShowPlayerControls = true;
            _showRating = settings.ShowRating;
            _showRemainingTime = settings.ShowRemainingTime;
            RefreshTrackInfo();
            Invalidate();
        }

        public void ReloadCustomButtonIcons()
        {
            foreach (Image image in _customButtonIconCache.Values)
                image.Dispose();
            _customButtonIconCache.Clear();
            _customButtonIconFailures.Clear();
            Invalidate();
        }

        public void RefreshVolume()
        {
            if (DateTime.UtcNow < _volumeSetUntil)
                return;
            try
            {
                bool changed = false;
                if (_api.Player_GetVolume != null)
                {
                    float volume = _api.Player_GetVolume();
                    _volumeApiUsesUnitRange = volume >= 0f && volume <= 1f;
                    _volumeApiRangeKnown = true;
                    SetVolumeDisplayLevel(_volumeApiUsesUnitRange ? volume * 100f : volume);
                    changed = true;
                }
                if (_api.Player_GetMute != null)
                {
                    _muted = _api.Player_GetMute();
                    changed = true;
                }
                if (changed)
                    Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("read volume", ex);
            }
        }

        private void RefreshTrackInfo()
        {
            _trackInfo = ReadMetadataTags(_settings.TrackInfoTags, _settings.TrackInfoTag,
                Plugin.CreateTrackInfoTagOptions(), "track info");
            RefreshProgressTagText();
        }

        private string ReadMetadataTags(string savedTags, int legacyTag,
            Plugin.MetadataTagOption[] availableTags, string description)
        {
            try
            {
                if (_api.NowPlaying_GetFileTag == null)
                    return string.Empty;

                List<int> tags = new List<int>();
                if (!string.IsNullOrWhiteSpace(savedTags))
                {
                    foreach (string value in savedTags.Split(','))
                    {
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tag) &&
                            Array.Exists(availableTags, option => option.Value == tag))
                            tags.Add(tag);
                    }
                }
                if (tags.Count == 0 && Array.Exists(availableTags, option => option.Value == legacyTag))
                    tags.Add(legacyTag);

                List<string> values = new List<string>();
                foreach (int tag in tags)
                {
                    string value = _api.NowPlaying_GetFileTag((Plugin.MetaDataType)tag);
                    if (!string.IsNullOrWhiteSpace(value))
                        values.Add(value.Trim());
                }
                return string.Join(" - ", values);
            }
            catch (Exception ex)
            {
                TraceArtworkError(description, ex);
                return string.Empty;
            }
        }

        private string GetArtworkPath()
        {
            string path = TryGetArtworkPath(_api.NowPlaying_GetArtwork, "current artwork");
            if (path != null)
                return path;

            path = TryGetArtworkPath(_api.NowPlaying_GetDownloadedArtwork, "downloaded artwork");
            if (path != null)
                return path;

            path = TryGetArtworkPath(_api.NowPlaying_GetArtworkUrl, "artwork URL");
            if (path != null)
                return path;

            return TryGetArtworkPath(_api.NowPlaying_GetDownloadedArtworkUrl, "downloaded artwork URL");
        }

        private string TryGetArtworkPath(Plugin.NowPlaying_GetArtworkDelegate getter, string source)
        {
            if (getter == null)
                return null;

            try
            {
                string path = getter();
                if (string.IsNullOrWhiteSpace(path))
                    return null;

                Uri uri;
                if (Uri.TryCreate(path, UriKind.Absolute, out uri))
                {
                    if (!uri.IsFile)
                        return null;
                    path = uri.LocalPath;
                }
                return File.Exists(path) ? path : null;
            }
            catch (Exception ex)
            {
                TraceArtworkError(source, ex);
                return null;
            }
        }

        private Image GetEmbeddedArtwork()
        {
            if (string.IsNullOrEmpty(_trackUrl) || _api.Library_GetArtworkEx == null)
                return null;

            try
            {
                Plugin.PictureLocations locations;
                string artworkUrl;
                byte[] imageData;
                if (!_api.Library_GetArtworkEx(_trackUrl, 0, true, out locations, out artworkUrl, out imageData) ||
                    imageData == null || imageData.Length == 0)
                    return null;

                using (MemoryStream stream = new MemoryStream(imageData))
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
            catch (Exception ex)
            {
                TraceArtworkError("embedded artwork", ex);
                return null;
            }
        }

        private void TraceArtworkError(string operation, Exception ex)
        {
            PluginLog.Error(operation, ex);
        }

        private void ClearArtworkCache()
        {
            foreach (Image image in _imageCache.Values)
                image.Dispose();
            _imageCache.Clear();
            foreach (Image image in _customButtonIconCache.Values)
                image.Dispose();
            _customButtonIconCache.Clear();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int width = ClientSize.Width;
            int height = ClientSize.Height;
            if (width <= 0 || height <= 0)
                return;

            Graphics graphics = e.Graphics;
            graphics.Clear(DefaultBackground);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            // Grayscale anti-aliasing without grid-fitting: smooth, even letter edges on the scaled surface.
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            // Keep the invalid-rectangle clip so partial repaints stay cheap.
            graphics.IntersectClip(ClientRectangle);
            DrawBackground(graphics, width, height);
            _scale = Math.Min(width / 1920f, height / 1080f);
            if (_scale <= 0f)
                return;

            GraphicsState state = graphics.Save();
            graphics.ScaleTransform(_scale, _scale);
            float panelWidth = width / _scale;
            float panelHeight = height / _scale;
            DrawPlayerControls(graphics, new RectangleF(0f, 0f, panelWidth, panelHeight));
            graphics.Restore(state);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Invalidate();
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                MouseClick -= HandleMouseClick;
                MouseMove -= HandleMouseMove;
                MouseDown -= HandleMouseDown;
                MouseUp -= HandleMouseUp;
                _buttonToolTip.Dispose();
                _tagMarqueeTimer.Stop();
                _tagMarqueeTimer.Dispose();
                _volumeSlideTimer.Stop();
                _volumeSlideTimer.Dispose();
                if (_artworkPopup != null && !_artworkPopup.IsDisposed)
                    _artworkPopup.Close();
                foreach (Image image in _imageCache.Values)
                    image.Dispose();
                _imageCache.Clear();
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>Makes a vertical gradient run top - middle - bottom (middle at the halfway point).</summary>
        internal static void ApplyMiddleColor(LinearGradientBrush brush, Color top, Color middle, Color bottom)
        {
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors = new[] { top, middle, bottom },
                Positions = new[] { 0f, 0.5f, 1f }
            };
        }

        private void DrawBackground(Graphics graphics, float width, float height)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.FromArgb(_settings.BackgroundTopArgb),
                Color.FromArgb(_settings.BackgroundBottomArgb),
                LinearGradientMode.Vertical))
            {
                if (_settings.BackgroundMiddleEnabled)
                    ApplyMiddleColor(brush, Color.FromArgb(_settings.BackgroundTopArgb),
                        Color.FromArgb(_settings.BackgroundMiddleArgb), Color.FromArgb(_settings.BackgroundBottomArgb));
                graphics.FillRectangle(brush, 0, 0, width, height);
            }
        }

        /// <summary>Everything that makes up the look of a display frame (main display or the progress bar's mini display).</summary>
        private sealed class DisplayFrameStyle
        {
            public bool ShowBorder, BorderMiddleEnabled, FillEnabled, FillMiddleEnabled, BackgroundMiddleEnabled;
            public int Style, BorderWidth, NeumorphDistance;
            public int BorderTopArgb, BorderBottomArgb, BorderMiddleArgb;
            public int FillTopArgb, FillBottomArgb, FillMiddleArgb;
            public int BackgroundTopArgb, BackgroundBottomArgb, BackgroundMiddleArgb;
        }


        /// <summary>The progress bar's mini display frame: its own border, shadow and inside settings.</summary>
        private void DrawMiniDisplayFrame(Graphics graphics, RectangleF frame)
        {
            float radius = Math.Min(_settings.MiniDisplayCornerRadius / _scale, Math.Min(frame.Width, frame.Height) / 2f);
            DrawDisplayFrame(graphics, frame, radius, new DisplayFrameStyle
            {
                ShowBorder = _settings.MiniDisplayShowBorder,
                Style = _settings.MiniDisplayBorderStyle,
                BorderWidth = _settings.MiniDisplayBorderWidth,
                NeumorphDistance = _settings.MiniDisplayNeumorphDistance,
                BorderTopArgb = _settings.MiniDisplayBorderTopArgb,
                BorderBottomArgb = _settings.MiniDisplayBorderBottomArgb,
                BorderMiddleEnabled = _settings.MiniDisplayBorderMiddleEnabled,
                BorderMiddleArgb = _settings.MiniDisplayBorderMiddleArgb,
                FillEnabled = _settings.MiniDisplayFillEnabled,
                FillTopArgb = _settings.MiniDisplayFillTopArgb,
                FillBottomArgb = _settings.MiniDisplayFillBottomArgb,
                FillMiddleEnabled = _settings.MiniDisplayFillMiddleEnabled,
                FillMiddleArgb = _settings.MiniDisplayFillMiddleArgb,
                BackgroundTopArgb = _settings.BackgroundTopArgb,
                BackgroundBottomArgb = _settings.BackgroundBottomArgb,
                BackgroundMiddleEnabled = _settings.BackgroundMiddleEnabled,
                BackgroundMiddleArgb = _settings.BackgroundMiddleArgb
            });
        }

        private void DrawDisplayFrame(Graphics graphics, RectangleF display, float cornerRadius, DisplayFrameStyle f)
        {
            if (display.Width <= 0 || display.Height <= 0)
                return;

            using (GraphicsPath displayPath = RoundedRectangle(display, cornerRadius))
            using (LinearGradientBrush background = new LinearGradientBrush(display,
                Color.FromArgb(f.FillEnabled ? f.FillTopArgb : f.BackgroundTopArgb),
                Color.FromArgb(f.FillEnabled ? f.FillBottomArgb : f.BackgroundBottomArgb),
                LinearGradientMode.Vertical))
            {
                if (f.FillEnabled)
                {
                    if (f.FillMiddleEnabled)
                        ApplyMiddleColor(background, Color.FromArgb(f.FillTopArgb),
                            Color.FromArgb(f.FillMiddleArgb), Color.FromArgb(f.FillBottomArgb));
                }
                else if (f.BackgroundMiddleEnabled)
                    ApplyMiddleColor(background, Color.FromArgb(f.BackgroundTopArgb),
                        Color.FromArgb(f.BackgroundMiddleArgb), Color.FromArgb(f.BackgroundBottomArgb));
                if (f.ShowBorder && (f.BorderWidth > 0 || f.Style != 0))
                {
                    float borderWidth = f.BorderWidth / _scale;
                    RectangleF outerBounds = RectangleF.Inflate(display, borderWidth, borderWidth);
                    using (GraphicsPath outerPath = RoundedRectangle(outerBounds, cornerRadius + borderWidth))
                    using (LinearGradientBrush borderGradient = new LinearGradientBrush(outerBounds,
                        Color.FromArgb(f.BorderTopArgb),
                        Color.FromArgb(f.BorderBottomArgb),
                        LinearGradientMode.Vertical))
                    using (Pen outerEdge = new Pen(Color.FromArgb(65, 95, 95, 95), 1f / _scale))
                    {
                        if (f.BorderMiddleEnabled)
                            ApplyMiddleColor(borderGradient, Color.FromArgb(f.BorderTopArgb),
                                Color.FromArgb(f.BorderMiddleArgb), Color.FromArgb(f.BorderBottomArgb));
                        // GDI+ repeats the first colour on the last pixel row of a gradient (the light line at the bottom)
                        borderGradient.WrapMode = WrapMode.TileFlipXY;
                        bool raisedBorder = f.Style != 0;
                        if (raisedBorder)
                        {
                            // soft light / dark shadows around the outside of the coloured border band
                            _neumorphShadowsOnly = true;
                            try
                            {
                                DrawNeumorphicFace(graphics, outerBounds, cornerRadius + borderWidth, false, false,
                                    f.NeumorphDistance);
                            }
                            finally { _neumorphShadowsOnly = false; }
                        }
                        graphics.FillPath(borderGradient, outerPath);
                        if (!raisedBorder)
                            graphics.DrawPath(outerEdge, outerPath);
                    }
                }

                int neumorphicPx = Math.Max(2, Math.Min(10, f.NeumorphDistance));
                bool displayNeumorphic = f.ShowBorder && f.Style != 0;
                background.WrapMode = WrapMode.TileFlipXY;
                graphics.FillPath(background, displayPath);
                if (displayNeumorphic && f.Style == 2)
                    DrawInnerShadow(graphics, display, cornerRadius, neumorphicPx);
                if (f.ShowBorder && f.Style == 0)
                {
                    using (Pen innerEdge = new Pen(Color.FromArgb(90, 100, 100, 100), 1f / _scale))
                        graphics.DrawPath(innerEdge, displayPath);
                }
            }
        }

        /// <summary>
        /// Soft dark shading along the inside of a rounded shape (all four sides the same, fading inwards):
        /// no light highlight and no offset copies, so there are no stripes in the corners or along one side.
        /// </summary>
        private void DrawInnerShadow(Graphics graphics, RectangleF bounds, float radius, int distancePx,
            int strengthPercent = -1)
        {
            if (bounds.Width <= 0f || bounds.Height <= 0f)
                return;
            float distance = Math.Max(2, distancePx) / _scale;
            int layers = Math.Max(3, Math.Min(strengthPercent >= 0 ? 24 : 12, distancePx));
            float step = distance / layers;
            float strength = Math.Max(0.1f, Math.Min(1f,
                (strengthPercent >= 0 ? strengthPercent : _settings.PlayerBarNeumorphStrength) / 100f));
            Color dark = MixColors(BackgroundColorAt(bounds.Top + bounds.Height / 2f), Color.Black, 0.55f);
            int alpha = (int)Math.Max(1f, Math.Min(255f, 255f * strength * 0.8f / layers));
            SmoothingMode smoothing = graphics.SmoothingMode;
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float reach = 1.5f / _scale;
                // Same light direction as the raised border (light from the top-left): the inside is shaded
                // only along the top and left edges. Each layer is the area between the shape and a copy of it
                // shifted down-right, so the bottom and right edges get no shadow.
                RectangleF outer = RectangleF.Inflate(bounds, distance * 2f + 4f, distance * 2f + 4f);
                using (GraphicsPath clipPath = RoundedRectangle(RectangleF.Inflate(bounds, reach, reach), radius + reach))
                using (SolidBrush shadow = new SolidBrush(Color.FromArgb(alpha, dark)))
                {
                    graphics.SetClip(clipPath, CombineMode.Intersect);
                    for (int i = 1; i <= layers; i++)
                    {
                        float offset = step * i;
                        using (GraphicsPath shade = new GraphicsPath(FillMode.Alternate))
                        {
                            shade.AddRectangle(outer);
                            using (GraphicsPath shifted = RoundedRectangle(new RectangleF(
                                bounds.X + offset, bounds.Y + offset, bounds.Width, bounds.Height), radius))
                                shade.AddPath(shifted, false);
                            graphics.FillPath(shadow, shade);
                        }
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
                graphics.SmoothingMode = smoothing;
            }
        }

        /// <summary>Raised gradient border around the cover, with soft neumorphic shadows outside it (like the display border).</summary>

        /// <summary>Raised gradient border (with soft shadows outside it) around any rounded shape; widths in px.</summary>
        private void DrawRaisedGradientBorder(Graphics graphics, RectangleF bounds, float radius, int borderWidthPx,
            int distancePx, int topArgb, int bottomArgb, bool middleEnabled, int middleArgb)
        {
            float borderWidth = borderWidthPx / _scale;
            RectangleF outer = RectangleF.Inflate(bounds, borderWidth, borderWidth);
            float outerRadius = radius + borderWidth;
            _neumorphShadowsOnly = true;
            try
            {
                DrawNeumorphicFace(graphics, outer, outerRadius, false, false, distancePx);
            }
            finally { _neumorphShadowsOnly = false; }
            if (borderWidth <= 0f)
                return;
            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                using (GraphicsPath outerPath = RoundedRectangle(outer, outerRadius))
                using (LinearGradientBrush band = new LinearGradientBrush(outer,
                    Color.FromArgb(topArgb), Color.FromArgb(bottomArgb),
                    LinearGradientMode.Vertical))
                {
                    if (middleEnabled)
                        ApplyMiddleColor(band, Color.FromArgb(topArgb),
                            Color.FromArgb(middleArgb), Color.FromArgb(bottomArgb));
                    band.WrapMode = WrapMode.TileFlipXY;
                    graphics.FillPath(band, outerPath);
                }
            }
            finally { graphics.SmoothingMode = smoothing; }
        }

        private void DrawPlayerControls(Graphics graphics, RectangleF displayBounds)
        {
            Array.Clear(_playerControlBounds, 0, _playerControlBounds.Length);
            Array.Clear(_outputEqSideBounds, 0, _outputEqSideBounds.Length);
            Array.Clear(_loudnessCellBounds, 0, _loudnessCellBounds.Length);
            _volumeSliderBounds = RectangleF.Empty;
            _playerRatingBounds = RectangleF.Empty;
            _progressBarBounds = RectangleF.Empty;
            _elapsedTimeBounds = RectangleF.Empty;
            _durationTimeBounds = RectangleF.Empty;
            _tagMarqueeSeen = false;
            if (displayBounds.Width <= 0f)
            {
                StopTagMarquee();
                return;
            }

            List<int> elements = _settings.PlayerControlElementOrder
                .Where(IsPlayerElementVisible).ToList();
            float rowHeight = 24f / _scale;
            for (int action = 0; action < _playerControlBounds.Length; action++)
                if (IsPlayerButtonShown(action))
                    rowHeight = Math.Max(rowHeight,
                        _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[action]] / _scale);
            for (int toolbar = 0; toolbar < 2; toolbar++)
                if (_settings.IntegratedToolbarVisible[toolbar])
                    rowHeight = Math.Max(rowHeight,
                        (_settings.IntegratedToolbarHeights[toolbar] +
                            2 * _settings.IntegratedToolbarPedestalVerticalGap[toolbar]) / _scale);
            if (_settings.ShowPlaybackProgress && (_settings.ProgressBarShowTags || _settings.ProgressBarMiniDisplay || TimesAboveBar()))
                rowHeight = Math.Max(rowHeight, ProgressBlockHeight());
            if (_settings.ShowVolumeSlider)
                rowHeight = Math.Max(rowHeight,
                    _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[4]] / _scale * 1.4f);
            if (_showRating)
                rowHeight = Math.Max(rowHeight, _settings.RatingStarSize / _scale);

            float y = displayBounds.Top + (displayBounds.Height - rowHeight) / 2f +
                _settings.PlayerControlsVerticalOffset / _scale;
            Plugin.PlayState state = Plugin.PlayState.Stopped;
            if (_api.Player_GetPlayState != null)
            {
                try
                {
                    state = _api.Player_GetPlayState();
                }
                catch (Exception ex)
                {
                    TraceArtworkError("read player state", ex);
                }
            }

            ReadPlayerControlStates();
            DrawPlayerElementGroup(graphics, elements, displayBounds, y, rowHeight, state);
            if (!_tagMarqueeSeen)
                StopTagMarquee();
        }

        private bool IsPlayerElementVisible(int element)
        {
            return element == 34 || element == 35
                ? _settings.IntegratedToolbarVisible[element - 34]
                : IsPlayerButtonElement(element)
                ? IsPlayerButtonShown(element)
                : IsSpacerElement(element) ? _settings.SpacerExists[element - 24]
                : element == 11 ? _settings.ShowVolumeSlider
                : element == 12 ? _showRating && !RatingInsideProgress()
                : element == 13 && _settings.ShowPlaybackProgress;
        }

        /// <summary>How much wider than normal the mini display frame is (1 = normal). The bar itself keeps its length.</summary>
        private float MiniLengthFactor()
        {
            return _settings.ProgressBarMiniDisplay
                ? Math.Max(1f, Math.Min(3f, _settings.ProgressBarMiniLength / 100f)) : 1f;
        }

        /// <summary>True when the stars are drawn inside the progress bar's mini display frame.</summary>
        private bool RatingInsideProgress()
        {
            return _showRating && _settings.RatingMiniDisplay && _settings.ShowPlaybackProgress &&
                _settings.ProgressBarMiniDisplay;
        }

        /// <summary>Times sit in a row above the bar: by setting, or always when the stars share that row.</summary>
        private bool TimesAboveBar()
        {
            return _settings.ProgressBarTimesAbove || RatingInsideProgress();
        }

        /// <summary>Height (device pixels) of the row above the bar: the times, or the stars when they are taller.</summary>
        private float ProgressTimesRowPx()
        {
            float row = _settings.PlaybackTimeFontSize * 1.45f;
            return RatingInsideProgress() ? Math.Max(row, _settings.RatingStarSize) : row;
        }

        private float ProgressBlockHeight()
        {
            float height = 24f / _scale;
            if (_settings.ProgressBarShowTags)
                height += Math.Max(0f, _settings.ProgressBarTagFontSize * 1.45f + _settings.ProgressBarTagGap) / _scale;
            if (TimesAboveBar())
                height += Math.Max(0f, ProgressTimesRowPx() + _settings.ProgressBarTimeGap) / _scale;
            if (_settings.ProgressBarMiniDisplay)
                height += 2f * _settings.ProgressBarMiniPadding / _scale;
            return height;
        }

        private void DrawProgressTags(Graphics graphics, RectangleF area)
        {
            if (string.IsNullOrEmpty(_progressTagText))
                return;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(_settings.ProgressBarTagColorArgb)))
            using (Font font = new Font("Segoe UI", _settings.ProgressBarTagFontSize / _scale,
                FontStyle.Regular, GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                string widthKey = _progressTagText + "\n" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture) +
                    "\n" + _scale.ToString(CultureInfo.InvariantCulture);
                if (!string.Equals(widthKey, _tagWidthKey, StringComparison.Ordinal))
                {
                    _tagWidthKey = widthKey;
                    _tagWidthCached = graphics.MeasureString(_progressTagText, font, PointF.Empty, format).Width;
                }
                float textWidth = _tagWidthCached;
                if (textWidth <= area.Width)
                {
                    StopTagMarquee();
                    graphics.DrawString(_progressTagText, font, brush, area, format);
                    return;
                }

                // too long: scroll it through the area (same behaviour as the display text)
                _tagMarqueeSeen = true;
                string key = _progressTagText + "\n" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture);
                if (!string.Equals(_tagMarqueeKey, key, StringComparison.Ordinal) || _tagMarqueeBounds != area)
                {
                    _tagMarqueeKey = key;
                    _tagMarqueeBounds = area;
                    _tagMarqueeStartedAt = DateTime.UtcNow;
                }
                if (!_tagMarqueeTimer.Enabled)
                    _tagMarqueeTimer.Start();
                format.Alignment = StringAlignment.Near;
                float gap = Math.Max(40f / _scale, font.Size * 1.5f);
                double elapsedSeconds = Math.Max(0d, (DateTime.UtcNow - _tagMarqueeStartedAt).TotalSeconds - 0.8d);
                float cycleWidth = textWidth + gap;
                float offset = (float)(elapsedSeconds * 38f / _scale % cycleWidth);
                GraphicsState saved = graphics.Save();
                try
                {
                    graphics.SetClip(area, CombineMode.Intersect);
                    graphics.DrawString(_progressTagText, font, brush,
                        new RectangleF(area.Left - offset, area.Top, textWidth + 8f / _scale, area.Height), format);
                    graphics.DrawString(_progressTagText, font, brush,
                        new RectangleF(area.Left - offset + cycleWidth, area.Top, textWidth + 8f / _scale, area.Height), format);
                }
                finally
                {
                    graphics.Restore(saved);
                }
            }
        }

        private void StopTagMarquee()
        {
            if (_tagMarqueeTimer.Enabled)
                _tagMarqueeTimer.Stop();
            _tagMarqueeKey = null;
        }

        private void InvalidateTagMarquee()
        {
            if (!Visible || IsDisposed || _scale <= 0f || _tagMarqueeBounds.IsEmpty)
            {
                StopTagMarquee();
                return;
            }
            if ((DateTime.UtcNow - _tagMarqueeStartedAt).TotalSeconds < 0.8d)
                return;
            Rectangle area = Rectangle.Ceiling(new RectangleF(
                _tagMarqueeBounds.X * _scale, _tagMarqueeBounds.Y * _scale,
                _tagMarqueeBounds.Width * _scale, _tagMarqueeBounds.Height * _scale));
            area.Inflate(2, 2);
            Invalidate(area);
        }

        private void RefreshProgressTagText()
        {
            string text = string.Empty;
            try
            {
                if (_settings.ProgressBarShowTags)
                {
                    int preset = _settings.ProgressBarTagPreset;
                    if (preset == 0)
                        text = _trackInfo ?? string.Empty;
                    else if (_api.NowPlaying_GetFileTag != null)
                    {
                        Plugin.MetaDataType[] tags;
                        switch (preset)
                        {
                            case 1: tags = new[] { Plugin.MetaDataType.Artist, Plugin.MetaDataType.TrackTitle }; break;
                            case 2: tags = new[] { Plugin.MetaDataType.TrackTitle }; break;
                            case 3: tags = new[] { Plugin.MetaDataType.Artist }; break;
                            case 4: tags = new[] { Plugin.MetaDataType.Album }; break;
                            default: tags = new[] { Plugin.MetaDataType.Artist, Plugin.MetaDataType.Album,
                                Plugin.MetaDataType.TrackTitle }; break;
                        }
                        List<string> values = new List<string>();
                        foreach (Plugin.MetaDataType tag in tags)
                        {
                            string value = _api.NowPlaying_GetFileTag(tag);
                            if (!string.IsNullOrWhiteSpace(value))
                                values.Add(value.Trim());
                        }
                        text = string.Join(" - ", values);
                    }
                }
            }
            catch (Exception ex)
            {
                TraceArtworkError("read progress bar tags", ex);
            }
            _progressTagText = text.Replace("\r", " ").Replace("\n", " ");
        }

        private float PlayerElementWidth(int element)
        {
            if (element == 34 || element == 35)
            {
                int toolbar = element - 34;
                return (_settings.IntegratedToolbarWidths[toolbar] +
                    2 * _settings.IntegratedToolbarPedestalHorizontalGap[toolbar]) / _scale;
            }
            if (IsPlayerButtonElement(element))
                return _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[element]] / _scale;
            if (IsSpacerElement(element))
                return _settings.SpacerWidths[element - 24] / _scale;
            if (element == 11)
                return _settings.PlayerControlVolumeWidth / _scale;
            if (element == 13)
                return (_settings.ProgressBarWidth +
                    (TimesAboveBar() ? 0f
                        : 2f * (ProgressTimeLabelWidth() + Math.Max(0, _settings.ProgressBarTimeGap))) +
                    (_settings.ProgressBarMiniDisplay ? 2f * _settings.ProgressBarMiniPadding : 0f)) / _scale * MiniLengthFactor();
            return _settings.RatingStarSize * 5f / _scale;
        }

        private void DrawPlayerElementGroup(Graphics graphics, List<int> elements,
            RectangleF displayBounds, float rowY, float rowHeight, Plugin.PlayState state)
        {
            if (elements.Count == 0)
                return;
            float width = 0f;
            for (int i = 0; i < elements.Count; i++)
                width += PlayerElementWidth(elements[i]) +
                    (i + 1 < elements.Count ? _settings.PlayerControlElementSpacing[elements[i]] / _scale : 0f);
            float x = displayBounds.Left + (displayBounds.Width - width) / 2f +
                _settings.PlayerControlsHorizontalOffset / _scale;
            for (int i = 0; i < elements.Count; i++)
            {
                int element = elements[i];
                float elementWidth = PlayerElementWidth(element);
                float y = rowY + _settings.PlayerControlElementOffsetY[element] / _scale;
                if (element == 34)
                {
                    int horizontalGap = _settings.IntegratedToolbarPedestalHorizontalGap[0];
                    int verticalGap = _settings.IntegratedToolbarPedestalVerticalGap[0];
                    float height = _settings.IntegratedToolbarHeights[0] / _scale;
                    RectangleF bounds = new RectangleF(
                        x + _settings.PlayerControlElementOffsetX[element] / _scale + horizontalGap / _scale,
                        y + (rowHeight - height) / 2f,
                        elementWidth - 2f * horizontalGap / _scale, height);
                    RectangleF pedestalBounds = RectangleF.Inflate(bounds,
                        horizontalGap / _scale, verticalGap / _scale);
                    _playerControlBounds[element] = pedestalBounds;
                    DrawIntegratedToolbarPedestal(graphics, pedestalBounds, 0,
                        _hoveredPlayerControl == element);
                    DrawOutputEqualiserControl(graphics, bounds);
                }
                else if (element == 35)
                {
                    int horizontalGap = _settings.IntegratedToolbarPedestalHorizontalGap[1];
                    int verticalGap = _settings.IntegratedToolbarPedestalVerticalGap[1];
                    float height = _settings.IntegratedToolbarHeights[1] / _scale;
                    RectangleF bounds = new RectangleF(
                        x + _settings.PlayerControlElementOffsetX[element] / _scale + horizontalGap / _scale,
                        y + (rowHeight - height) / 2f,
                        elementWidth - 2f * horizontalGap / _scale, height);
                    RectangleF pedestalBounds = RectangleF.Inflate(bounds,
                        horizontalGap / _scale, verticalGap / _scale);
                    _playerControlBounds[element] = pedestalBounds;
                    DrawIntegratedToolbarPedestal(graphics, pedestalBounds, 1,
                        _hoveredPlayerControl == element);
                    DrawLoudnessControl(graphics, bounds);
                }
                else if (IsPlayerButtonElement(element))
                {
                    int settingIndex = PlayerControlSettingIndices[element];
                    float buttonSize = elementWidth;
                    RectangleF bounds = new RectangleF(x, y + (rowHeight - buttonSize) / 2f,
                        buttonSize, buttonSize);
                    _playerControlBounds[element] = bounds;
                    DrawPlayerControlButton(graphics, bounds, element, settingIndex, state,
                        _settings.PlayerControlCornerPercents[settingIndex],
                        _settings.PlayerControlSquareCornerRadii[settingIndex],
                        _settings.PlayerControlIconPercents[settingIndex],
                        _settings.PlayerControlIconOffsetX[settingIndex],
                        _settings.PlayerControlIconOffsetY[settingIndex],
                        _hoveredPlayerControl == element);
                }
                else if (element == 11)
                {
                    float height = rowHeight * 1.4f;
                    _volumeSliderBounds = new RectangleF(x, y + (rowHeight - height) / 2f,
                        elementWidth, height);
                    DrawVolumeSlider(graphics, _volumeSliderBounds);
                }
                else if (element == 13)
                {
                    // optional mini display: the tags, the bar and the times sit inside a frame that follows the
                    // main display's style (border, colours, shadows, fill)
                    bool mini = _settings.ProgressBarMiniDisplay;
                    float miniPad = mini ? _settings.ProgressBarMiniPadding / _scale : 0f;
                    // a longer frame grows evenly on both sides; the bar, times and tags stay at their length
                    float extraWidth = mini ? elementWidth - elementWidth / MiniLengthFactor() : 0f;
                    float contentX = x + extraWidth / 2f + miniPad;
                    float contentWidth = Math.Max(20f / _scale, elementWidth - extraWidth - 2f * miniPad);
                    float tagHeight = _settings.ProgressBarShowTags ? _settings.ProgressBarTagFontSize * 1.45f / _scale : 0f;
                    float tagGap = _settings.ProgressBarShowTags ? _settings.ProgressBarTagGap / _scale : 0f;
                    float barBlock = 24f / _scale;
                    // times above the bar (optional): a row of its own between the tags and the bar
                    bool timesAbove = TimesAboveBar();
                    float timesRow = timesAbove ? ProgressTimesRowPx() / _scale : 0f;
                    float timesBlock = timesAbove ? Math.Max(0f, timesRow + _settings.ProgressBarTimeGap / _scale) : 0f;
                    float contentHeight = tagHeight + tagGap + timesBlock + barBlock;
                    float blockHeight = Math.Max(barBlock, contentHeight);
                    float blockTop = y + (rowHeight - contentHeight) / 2f;
                    if (mini)
                    {
                        RectangleF frame = new RectangleF(x, y + (rowHeight - blockHeight - 2f * miniPad) / 2f,
                            elementWidth, blockHeight + 2f * miniPad);
                        DrawMiniDisplayFrame(graphics, frame);
                    }
                    RectangleF progressArea = new RectangleF(contentX, y, contentWidth, rowHeight);
                    RectangleF timesArea = RectangleF.Empty;
                    if (timesAbove)
                    {
                        timesArea = new RectangleF(contentX, blockTop + tagHeight + tagGap, contentWidth, timesRow);
                        progressArea = new RectangleF(contentX, blockTop + tagHeight + tagGap + timesBlock,
                            contentWidth, barBlock);
                    }
                    if (_settings.ProgressBarShowTags)
                    {
                        // tags, times and bar are one object: the whole block is centred in the row
                        float sideInset = timesAbove ? 0f
                            : ProgressTimeLabelWidth() / _scale + Math.Max(0, _settings.ProgressBarTimeGap) / _scale;
                        float insetLeft = _settings.ProgressBarTagInsetLeft / _scale;
                        float insetRight = _settings.ProgressBarTagInsetRight / _scale;
                        DrawProgressTags(graphics, new RectangleF(contentX + sideInset + insetLeft,
                            blockTop + _settings.ProgressBarTagOffsetY / _scale,
                            Math.Max(20f / _scale, contentWidth - 2f * sideInset - insetLeft - insetRight), tagHeight));
                        progressArea = new RectangleF(contentX, blockTop + tagHeight + tagGap + timesBlock,
                            contentWidth, barBlock);
                    }
                    DrawProgressElement(graphics, progressArea, timesArea);
                    if (RatingInsideProgress() && timesArea.Width > 0f)
                    {
                        // the stars sit at the left end of the row above the bar, the times at its right end
                        float insideStar = _settings.RatingStarSize / _scale;
                        _playerRatingBounds = new RectangleF(timesArea.Left,
                            timesArea.Top + (timesArea.Height - insideStar) / 2f, insideStar * 5f, insideStar);
                        DrawPlayerRating(graphics, _playerRatingBounds);
                    }
                }
                else if (IsSpacerElement(element))
                {
                    // a space draws nothing: it only takes room in the row
                }
                else
                {
                    float starSize = _settings.RatingStarSize / _scale;
                    _playerRatingBounds = new RectangleF(x, y + (rowHeight - starSize) / 2f,
                        elementWidth, starSize);
                    DrawPlayerRating(graphics, _playerRatingBounds);
                }
                x += elementWidth + (i + 1 < elements.Count
                    ? _settings.PlayerControlElementSpacing[element] / _scale : 0f);
            }
        }

        private int IntegratedToolbarStyle()
        {
            if (_settings.IntegratedToolbarStyle >= 0)
                return Math.Min(3, _settings.IntegratedToolbarStyle);
            return _settings.PlayerBarButtonStyle == 2 ? 3 : _settings.PlayerBarButtonStyle;
        }

        private void DrawIntegratedToolbarFace(Graphics graphics, RectangleF bounds, bool active, bool hovered,
            int activeColorArgb = 0, int cornerRadius = -1, int idleColorArgb = 0)
        {
            int style = IntegratedToolbarStyle();
            float radius = Math.Min(Math.Min(bounds.Width, bounds.Height) / 2f,
                (cornerRadius >= 0 ? cornerRadius : _settings.IntegratedToolbarCornerRadius) / _scale);
            RectangleF face = active ? ScaleRectangle(bounds, 0.985f) : bounds;
            bool inset = active;
            Color idleColor = Color.FromArgb(idleColorArgb == 0
                ? _settings.IntegratedToolbarIdleColorArgb : idleColorArgb);
            Color activeColor = activeColorArgb == 0
                ? Color.FromArgb(_settings.PlayerControlOnColors[0])
                : Color.FromArgb(activeColorArgb);
            if (style == 1 || style == 2)
            {
                int previousStrength = _neumorphStrengthOverride;
                Color previousFace = _neumorphFaceColor;
                _neumorphStrengthOverride = _settings.IntegratedToolbarNeumorphStrength;
                _neumorphFaceColor = active ? activeColor : idleColor;
                try
                {
                    DrawNeumorphicFace(graphics, face, radius, inset, hovered,
                        _settings.IntegratedToolbarNeumorphDistance);
                }
                finally
                {
                    _neumorphStrengthOverride = previousStrength;
                    _neumorphFaceColor = previousFace;
                }
            }
            else if (style != 3)
            {
                Color fill = active ? MixColors(idleColor, activeColor, 0.55f)
                    : hovered ? MixColors(idleColor, Color.White, 0.16f) : idleColor;
                if (active)
                    fill = MixColors(fill, Color.Black, 0.08f);
                using (GraphicsPath path = RoundedRectangle(face, radius))
                using (LinearGradientBrush brush = new LinearGradientBrush(face,
                    MixColors(fill, Color.White, 0.06f), MixColors(fill, Color.Black, 0.06f),
                    LinearGradientMode.Vertical))
                using (Pen border = new Pen(Color.FromArgb(120, 120, 120, 120), 1f / _scale))
                {
                    graphics.FillPath(brush, path);
                    graphics.DrawPath(border, path);
                }
            }
        }

        private void DrawIntegratedToolbarPedestal(Graphics graphics, RectangleF bounds, int toolbarIndex,
            bool hovered)
        {
            DrawIntegratedToolbarFace(graphics, bounds, false, hovered, 0,
                _settings.IntegratedToolbarPedestalCornerRadius[toolbarIndex],
                _settings.IntegratedToolbarPedestalColorArgb[toolbarIndex]);
        }

        private void DrawOutputEqualiserControl(Graphics graphics, RectangleF bounds)
        {
            float innerGap = Math.Max(0f, Math.Min(_settings.IntegratedOutputPresetGap / _scale,
                bounds.Width * 0.4f));
            float availableWidth = Math.Max(0f, bounds.Width - innerGap);
            float outputWidth = availableWidth *
                Math.Max(10, Math.Min(90, _settings.IntegratedOutputButtonWidthPercent)) / 100f;
            float presetWidth = availableWidth - outputWidth;
            _outputEqSideBounds[0] = new RectangleF(bounds.Left, bounds.Top, outputWidth, bounds.Height);
            _outputEqSideBounds[1] = new RectangleF(bounds.Left + outputWidth + innerGap, bounds.Top,
                presetWidth, bounds.Height);

            DrawOutputDeviceCell(graphics, _outputEqSideBounds[0], _hoveredPlayerControl == 34);
            try { if (EqualiserText != null) EqualiserText(); } catch { }
            string presetIconPath = null;
            try { if (EqualiserIconPath != null) presetIconPath = EqualiserIconPath(); } catch { }
            DrawEqualiserCell(graphics, _outputEqSideBounds[1],
                _settings.IntegratedPresetsIconWidth, _settings.IntegratedPresetsIconHeight,
                _settings.IntegratedPresetsIconColorArgb, presetIconPath,
                _hoveredPlayerControl == 34);
        }

        private void DrawOutputDeviceCell(Graphics graphics, RectangleF bounds, bool hovered)
        {
            DrawIntegratedToolbarFace(graphics, bounds, false, hovered);

            string iconPath = null;
            try { if (OutputDeviceIconPath != null) iconPath = OutputDeviceIconPath(); } catch { }

            float requestedIcon = Math.Min(bounds.Height * Math.Max(20, Math.Min(80,
                _settings.IntegratedEqIconSize)) / 100f, BarSettings.OutputIconSize.Value / _scale);
            requestedIcon = Math.Min(requestedIcon, bounds.Width * 0.72f);
            float iconWidth = Math.Min(bounds.Width * 0.9f, requestedIcon *
                Math.Max(25, Math.Min(200, _settings.IntegratedOutputIconStretchHorizontal)) / 100f);
            float iconHeight = Math.Min(bounds.Height * 0.9f, requestedIcon *
                Math.Max(25, Math.Min(200, _settings.IntegratedOutputIconStretchVertical)) / 100f);
            if (requestedIcon > 0f && iconWidth > 0f && iconHeight > 0f)
            {
                RectangleF iconBounds = new RectangleF(
                    bounds.Left + (bounds.Width - iconWidth) / 2f + _settings.IntegratedEqIconOffsetX / _scale,
                    bounds.Top + (bounds.Height - iconHeight) / 2f +
                        _settings.IntegratedEqIconOffsetY / _scale,
                    iconWidth, iconHeight);
                Bitmap customIcon = IconCache.Get(iconPath);
                if (customIcon != null)
                    DrawTintedIcon(graphics, customIcon, iconBounds,
                        Color.FromArgb(_settings.IntegratedEqIconColorArgb));
                else
                {
                    using (Pen icon = new Pen(Color.FromArgb(_settings.IntegratedEqIconColorArgb),
                        Math.Max(1.3f / _scale, Math.Min(iconWidth, iconHeight) * 0.09f))
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round,
                        LineJoin = LineJoin.Round
                    })
                        DrawHeadphonesIcon(graphics, icon, iconBounds);
                }
            }
        }

        private static void DrawHeadphonesIcon(Graphics graphics, Pen pen, RectangleF bounds)
        {
            RectangleF arc = new RectangleF(bounds.Left + bounds.Width * 0.16f,
                bounds.Top + bounds.Height * 0.1f, bounds.Width * 0.68f, bounds.Height * 0.72f);
            graphics.DrawArc(pen, arc, 180f, 180f);
            float cupWidth = bounds.Width * 0.22f;
            float cupHeight = bounds.Height * 0.34f;
            using (GraphicsPath leftCup = RoundedRectangle(new RectangleF(bounds.Left + bounds.Width * 0.08f,
                bounds.Top + bounds.Height * 0.48f, cupWidth, cupHeight), cupWidth * 0.3f))
            using (GraphicsPath rightCup = RoundedRectangle(new RectangleF(bounds.Right - bounds.Width * 0.08f - cupWidth,
                bounds.Top + bounds.Height * 0.48f, cupWidth, cupHeight), cupWidth * 0.3f))
            {
                graphics.DrawPath(pen, leftCup);
                graphics.DrawPath(pen, rightCup);
            }
        }

        private void DrawEqualiserCell(Graphics graphics, RectangleF bounds, int iconWidthPercent,
            int iconHeightPercent, int iconColorArgb, string iconPath, bool hovered)
        {
            DrawIntegratedToolbarFace(graphics, bounds, false, hovered);
            float iconWidth = Math.Min(bounds.Width * Math.Max(10, Math.Min(100, iconWidthPercent)) / 100f,
                bounds.Width * 0.82f);
            float iconHeight = Math.Min(bounds.Height * Math.Max(10, Math.Min(100, iconHeightPercent)) / 100f,
                bounds.Height * 0.82f);
            if (iconWidth > 0f && iconHeight > 0f)
            {
                RectangleF iconBounds = new RectangleF(bounds.Left + (bounds.Width - iconWidth) / 2f,
                    bounds.Top + (bounds.Height - iconHeight) / 2f, iconWidth, iconHeight);
                Bitmap customIcon = IconCache.Get(iconPath);
                if (customIcon != null)
                    DrawTintedIcon(graphics, customIcon, iconBounds,
                        Color.FromArgb(iconColorArgb));
                else
                {
                    using (SolidBrush icon = new SolidBrush(Color.FromArgb(iconColorArgb)))
                        DrawEqualiserIcon(graphics, icon, iconBounds,
                            Math.Max(0, Math.Min(100, _settings.PlayerBarIconRoundness)) / 100f);
                }
            }
        }

        private static void DrawTintedIcon(Graphics graphics, Image icon, RectangleF bounds, Color color)
        {
            using (System.Drawing.Imaging.ImageAttributes attributes =
                new System.Drawing.Imaging.ImageAttributes())
            {
                attributes.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(new[]
                {
                    new[] { 0f, 0f, 0f, 0f, 0f },
                    new[] { 0f, 0f, 0f, 0f, 0f },
                    new[] { 0f, 0f, 0f, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { color.R / 255f, color.G / 255f, color.B / 255f, 0f, 1f }
                }));
                graphics.DrawImage(icon, Rectangle.Round(bounds), 0, 0, icon.Width, icon.Height,
                    GraphicsUnit.Pixel, attributes);
            }
        }

        private void DrawLoudnessControl(Graphics graphics, RectangleF bounds)
        {
            int mode = 0;
            try { if (LoudnessMode != null) mode = LoudnessMode(); } catch { }
            bool hovered = _hoveredPlayerControl == 35;

            float pad = Math.Max(3f / _scale, Math.Min(bounds.Width, bounds.Height) * 0.07f);
            RectangleF inner = RectangleF.Inflate(bounds, -pad, -pad);
            float horizontalGap = Math.Max(0f, Math.Min(_settings.IntegratedLoudnessHorizontalGap / _scale,
                inner.Width / 4f));
            float verticalGap = Math.Max(0f, Math.Min(_settings.IntegratedLoudnessVerticalGap / _scale,
                inner.Height / 3f));
            float toggleWidth = Math.Max(0f, (inner.Width - horizontalGap) * 0.31f);
            _loudnessCellBounds[0] = new RectangleF(inner.Left, inner.Top, toggleWidth, inner.Height);
            float gridLeft = inner.Left + toggleWidth + horizontalGap;
            float gridWidth = Math.Max(0f, inner.Right - gridLeft);
            float cellWidth = Math.Max(0f, (gridWidth - horizontalGap) / 2f);
            float cellHeight = Math.Max(0f, (inner.Height - verticalGap) / 2f);
            for (int i = 0; i < 4; i++)
            {
                int column = i % 2;
                int row = i / 2;
                _loudnessCellBounds[i + 1] = new RectangleF(gridLeft + column * (cellWidth + horizontalGap),
                    inner.Top + row * (cellHeight + verticalGap), cellWidth, cellHeight);
            }
            int toggleLabelIndex = mode > 0 ? 1 : 0;
            DrawLoudnessCell(graphics, _loudnessCellBounds[0], mode > 0,
                _settings.IntegratedLoudnessLabels[toggleLabelIndex], 0, hovered,
                _settings.IntegratedLoudnessActiveColors[toggleLabelIndex]);
            for (int i = 0; i < 4; i++)
                DrawLoudnessCell(graphics, _loudnessCellBounds[i + 1], mode == i + 2,
                    _settings.IntegratedLoudnessLabels[i + 2], i + 2, hovered,
                    _settings.IntegratedLoudnessActiveColors[i + 2]);
        }

        private void DrawLoudnessCell(Graphics graphics, RectangleF bounds, bool active, string label,
            int cell, bool hovered, int activeColorArgb)
        {
            bool cellHovered = _pressedLoudnessCell == cell ||
                (_hoveredPlayerControl == 35 && _hoveredLoudnessCell == cell);
            DrawIntegratedToolbarFace(graphics, bounds, active, hovered || cellHovered, activeColorArgb);
            Color textColor = Color.FromArgb(_settings.IntegratedLoudnessTextColorArgb);
            int textSize = cell == 0 ? _settings.IntegratedLoudnessToggleTextSize
                : _settings.IntegratedLoudnessModeTextSize;
            using (Font font = new Font("Segoe UI", Math.Max(6, textSize) / _scale,
                FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush brush = new SolidBrush(textColor))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
                graphics.DrawString(label, font, brush, bounds, format);
        }

        private void ReadPlayerControlStates()
        {
            try { if (_api.Player_GetMute != null) _muted = _api.Player_GetMute(); }
            catch (Exception ex) { TraceArtworkError("read mute state", ex); }
            if (_muted != _volumeMutedSeen)
            {
                StartVolumeSlide(_volumeMutedSeen);
                _volumeMutedSeen = _muted;
            }
            try { if (_api.Player_GetEqualiserEnabled != null) _equaliserEnabled = _api.Player_GetEqualiserEnabled(); }
            catch (Exception ex) { TraceArtworkError("read equaliser state", ex); }
            try { if (_api.Player_GetScrobbleEnabled != null) _scrobbleEnabled = _api.Player_GetScrobbleEnabled(); }
            catch (Exception ex) { TraceArtworkError("read scrobbling state", ex); }
            try { if (_api.Player_GetShuffle != null) _shuffleEnabled = _api.Player_GetShuffle(); }
            catch (Exception ex) { TraceArtworkError("read shuffle state", ex); }
            try { if (_api.Player_GetAutoDjEnabled != null) _autoDjEnabled = _api.Player_GetAutoDjEnabled(); }
            catch (Exception ex) { TraceArtworkError("read Auto-DJ state", ex); }
            try { if (_api.Player_GetRepeat != null) _repeatMode = _api.Player_GetRepeat(); }
            catch (Exception ex) { TraceArtworkError("read repeat state", ex); }
        }

        private float ProgressTimeLabelWidth()
        {
            return Math.Max(48f, _settings.PlaybackTimeFontSize * 4.5f); // device pixels
        }

        /// <summary>The progress bar as one element of the player bar row: elapsed | bar | total (or remaining).</summary>
        /// <summary>Neumorphic slider: an inset groove, a dark filled part and a raised round knob.</summary>
        private void DrawNeumorphicSlider(Graphics graphics, RectangleF track, float fraction, float thicknessPx, float knobPx,
            Color knobColor = default(Color))
        {
            fraction = Math.Max(0f, Math.Min(1f, fraction));
            float thickness = Math.Max(thicknessPx, 8f) / _scale;
            float centerY = track.Top + track.Height / 2f;
            RectangleF groove = new RectangleF(track.Left, centerY - thickness / 2f, track.Width, thickness);
            int grooveDistance = Math.Max(2, Math.Min(_settings.PlayerBarNeumorphDistance, (int)(Math.Max(thicknessPx, 8f) / 2.5f)));
            DrawNeumorphicFace(graphics, groove, thickness / 2f, true, false, grooveDistance);
            float knobCenterX = groove.Left + groove.Width * fraction;
            float pad = thickness * 0.24f;
            float fillWidth = knobCenterX - groove.Left - pad;
            if (fillWidth > 1f / _scale)
            {
                SmoothingMode smoothing = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath fillPath = RoundedRectangle(new RectangleF(groove.Left + pad, groove.Top + pad,
                    Math.Max(thickness - 2f * pad, fillWidth), thickness - 2f * pad), (thickness - 2f * pad) / 2f))
                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(95, 95, 100)))
                    graphics.FillPath(fillBrush, fillPath);
                graphics.SmoothingMode = smoothing;
            }
            float knob = knobPx / _scale;
            RectangleF knobBounds = new RectangleF(knobCenterX - knob / 2f, centerY - knob / 2f, knob, knob);
            _neumorphFaceColor = knobColor;
            try
            {
                DrawNeumorphicFace(graphics, knobBounds, knob / 2f, false, false,
                    Math.Max(2, Math.Min(_settings.PlayerBarNeumorphDistance, 4)));
            }
            finally { _neumorphFaceColor = Color.Empty; }
        }

        private void DrawProgressElement(Graphics graphics, RectangleF area, RectangleF timesArea = default(RectangleF))
        {
            int duration = 0;
            int position = 0;
            try { if (_api.NowPlaying_GetDuration != null) duration = _api.NowPlaying_GetDuration(); }
            catch (Exception ex) { TraceArtworkError("read track duration", ex); }
            try { if (_api.Player_GetPosition != null) position = _api.Player_GetPosition(); }
            catch (Exception ex) { TraceArtworkError("read playback position", ex); }
            duration = Math.Max(0, duration);
            position = Math.Max(0, Math.Min(duration, position));

            float labelWidth = ProgressTimeLabelWidth() / _scale;
            bool timesAbove = timesArea.Width > 0f;
            float gap = Math.Max(0, _settings.ProgressBarTimeGap) / _scale;
            float hitHeight = 24f / _scale;
            float top = area.Top + (area.Height - hitHeight) / 2f;
            float centerY = area.Top + area.Height / 2f;
            // times beside the bar: bar between two labels; times above: the bar spans the full width
            float barLeft = timesAbove ? area.Left : area.Left + labelWidth + gap;
            float barWidth = timesAbove ? area.Width : Math.Max(0f, area.Width - 2f * (labelWidth + gap));
            float barHeight = Math.Max(2, _settings.ProgressBarThickness) / _scale;
            if (timesAbove)
            {
                _elapsedTimeBounds = new RectangleF(timesArea.Left, timesArea.Top, labelWidth, timesArea.Height);
                _durationTimeBounds = new RectangleF(timesArea.Right - labelWidth, timesArea.Top, labelWidth, timesArea.Height);
            }
            else
            {
                _elapsedTimeBounds = new RectangleF(area.Left, top, labelWidth, hitHeight);
                _durationTimeBounds = new RectangleF(barLeft + barWidth + gap, top, labelWidth, hitHeight);
            }
            _progressBarBounds = new RectangleF(barLeft, top, barWidth, hitHeight);
            float fraction = duration > 0 ? position / (float)duration : 0f;
            RectangleF trackBounds = new RectangleF(barLeft, centerY - barHeight / 2f, barWidth, barHeight);
            using (SolidBrush track = new SolidBrush(Color.FromArgb(160, 160, 160)))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(75, 75, 75)))
            using (SolidBrush text = new SolidBrush(Color.FromArgb(65, 65, 65)))
            using (Font font = new Font("Segoe UI", _settings.PlaybackTimeFontSize / _scale,
                FontStyle.Regular, GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (StringFormat nearFormat = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (StringFormat farFormat = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                if (_settings.ProgressBarNeumorphic)
                    DrawNeumorphicSlider(graphics, trackBounds, fraction, Math.Max(2, _settings.ProgressBarThickness),
                        Math.Max(14f, _settings.ProgressBarThickness * 2.4f));
                else
                {
                    graphics.FillRectangle(track, trackBounds);
                    graphics.FillRectangle(fill, new RectangleF(trackBounds.Left,
                        trackBounds.Top, trackBounds.Width * fraction, trackBounds.Height));
                }
                string totalText = FormatPlaybackTime(_showRemainingTime ? position - duration : duration);
                if (timesAbove && RatingInsideProgress())
                {
                    // stars on the left, "elapsed / total" together on the right; a click on it switches total / remaining
                    string combinedText = FormatPlaybackTime(position) + " / " + totalText;
                    float combinedWidth = Math.Min(timesArea.Width,
                        graphics.MeasureString(combinedText, font, PointF.Empty, farFormat).Width + 2f / _scale);
                    _durationTimeBounds = new RectangleF(timesArea.Right - combinedWidth, timesArea.Top,
                        combinedWidth, timesArea.Height);
                    _elapsedTimeBounds = _durationTimeBounds;
                    graphics.DrawString(combinedText, font, text, _durationTimeBounds, farFormat);
                }
                else
                {
                    graphics.DrawString(FormatPlaybackTime(position),
                        font, text, _elapsedTimeBounds, timesAbove ? nearFormat : format);
                    graphics.DrawString(totalText,
                        font, text, _durationTimeBounds, timesAbove ? farFormat : format);
                }
            }
        }

        private static string FormatPlaybackTime(int milliseconds)
        {
            int totalSeconds = Math.Abs(milliseconds) / 1000;
            string value = totalSeconds >= 3600
                ? (totalSeconds / 3600).ToString(CultureInfo.InvariantCulture) + ":" +
                    (totalSeconds / 60 % 60).ToString("00", CultureInfo.InvariantCulture) + ":" +
                    (totalSeconds % 60).ToString("00", CultureInfo.InvariantCulture)
                : (totalSeconds / 60).ToString(CultureInfo.InvariantCulture) + ":" +
                    (totalSeconds % 60).ToString("00", CultureInfo.InvariantCulture);
            return milliseconds < 0 ? "-" + value : value;
        }

        private static Color MixColors(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)Math.Round(from.R + (to.R - from.R) * amount),
                (int)Math.Round(from.G + (to.G - from.G) * amount),
                (int)Math.Round(from.B + (to.B - from.B) * amount));
        }

        /// <summary>The panel background colour at a vertical position (logical units), so a neumorphic face blends in.</summary>
        private Color BackgroundColorAt(float y)
        {
            float height = Math.Max(1f, Height / Math.Max(0.001f, _scale));
            float t = Math.Max(0f, Math.Min(1f, y / height));
            Color top = Color.FromArgb(_settings.BackgroundTopArgb);
            Color bottom = Color.FromArgb(_settings.BackgroundBottomArgb);
            if (!_settings.BackgroundMiddleEnabled)
                return MixColors(top, bottom, t);
            Color middle = Color.FromArgb(_settings.BackgroundMiddleArgb);
            return t < 0.5f ? MixColors(top, middle, t * 2f) : MixColors(middle, bottom, (t - 0.5f) * 2f);
        }

        /// <summary>
        /// Neumorphic ("soft UI") face: same colour as the background, a light shadow to the top-left and a dark
        /// shadow to the bottom-right. Inset (pressed / switched on) flips the shadows to the inside.
        /// The soft edge is built from stacked, slightly shifted copies of the shape (no per-frame blur).
        /// </summary>
        private void DrawNeumorphicFace(Graphics graphics, RectangleF bounds, float radius, bool inset, bool hovered)
        {
            DrawNeumorphicFace(graphics, bounds, radius, inset, hovered, _settings.PlayerBarNeumorphDistance);
        }

        private void DrawNeumorphicFace(Graphics graphics, RectangleF bounds, float radius, bool inset, bool hovered,
            int distancePx)
        {
            Color baseColor = BackgroundColorAt(bounds.Top + bounds.Height / 2f);
            float distance = Math.Max(1, distancePx) / _scale;
            int layers = Math.Max(2, Math.Min(14, distancePx));
            float step = distance / layers;
            float strength = Math.Max(0.1f, Math.Min(1f, (_neumorphStrengthOverride >= 0
                ? _neumorphStrengthOverride : _settings.PlayerBarNeumorphStrength) / 100f)) * (hovered ? 1.15f : 1f);
            int darkAlpha = (int)Math.Max(1f, Math.Min(255f, 255f * strength * 0.9f / layers));
            int lightAlpha = (int)Math.Max(1f, Math.Min(255f, 255f * strength * 1.1f / layers));
            Color dark = MixColors(baseColor, Color.Black, 0.45f);
            Color light = MixColors(baseColor, Color.White, 0.95f);
            Color faceTop = MixColors(baseColor, Color.White, hovered ? 0.14f : 0.07f);
            Color faceBottom = MixColors(baseColor, Color.Black, 0.07f);
            if (!_neumorphFaceColor.IsEmpty)
            {
                faceTop = MixColors(_neumorphFaceColor, Color.White, hovered ? 0.14f : 0.07f);
                faceBottom = MixColors(_neumorphFaceColor, Color.Black, 0.07f);
            }

            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                if (!inset)
                {
                    GraphicsState shadowState = graphics.Save();
                    if (_neumorphShadowsOnly)
                    {
                        float tuck = 1.5f / _scale;
                        using (GraphicsPath hole = RoundedRectangle(RectangleF.Inflate(bounds, -tuck, -tuck),
                            Math.Max(0f, radius - tuck)))
                            graphics.SetClip(hole, CombineMode.Exclude);
                    }
                    using (SolidBrush darkBrush = new SolidBrush(Color.FromArgb(darkAlpha, dark)))
                    using (SolidBrush lightBrush = new SolidBrush(Color.FromArgb(lightAlpha, light)))
                    {
                        for (int i = 1; i <= layers; i++)
                        {
                            float offset = step * i;
                            using (GraphicsPath shadow = RoundedRectangle(
                                new RectangleF(bounds.X + offset, bounds.Y + offset, bounds.Width, bounds.Height), radius))
                                graphics.FillPath(darkBrush, shadow);
                            using (GraphicsPath glow = RoundedRectangle(
                                new RectangleF(bounds.X - offset, bounds.Y - offset, bounds.Width, bounds.Height), radius))
                                graphics.FillPath(lightBrush, glow);
                        }
                    }
                    graphics.Restore(shadowState);
                    if (!_neumorphShadowsOnly)
                        using (GraphicsPath facePath = RoundedRectangle(bounds, radius))
                        using (LinearGradientBrush face = new LinearGradientBrush(bounds, faceTop, faceBottom,
                            LinearGradientMode.ForwardDiagonal))
                            graphics.FillPath(face, facePath);
                }
                else
                {
                    using (GraphicsPath facePath = RoundedRectangle(bounds, radius))
                    {
                        using (LinearGradientBrush face = new LinearGradientBrush(bounds, faceBottom, faceTop,
                            LinearGradientMode.ForwardDiagonal))
                            graphics.FillPath(face, facePath);
                        GraphicsState state = graphics.Save();
                        try
                        {
                            graphics.SetClip(facePath, CombineMode.Intersect);
                            RectangleF outer = RectangleF.Inflate(bounds, distance * 2f + 4f, distance * 2f + 4f);
                            using (SolidBrush darkBrush = new SolidBrush(Color.FromArgb(darkAlpha, dark)))
                            using (SolidBrush lightBrush = new SolidBrush(Color.FromArgb(lightAlpha, light)))
                            {
                                for (int i = 1; i <= layers; i++)
                                {
                                    float offset = step * i * 0.8f;
                                    using (GraphicsPath shade = new GraphicsPath(FillMode.Alternate))
                                    {
                                        shade.AddRectangle(outer);
                                        using (GraphicsPath shifted = RoundedRectangle(new RectangleF(
                                            bounds.X + offset, bounds.Y + offset, bounds.Width, bounds.Height), radius))
                                            shade.AddPath(shifted, false);
                                        graphics.FillPath(darkBrush, shade);
                                    }
                                    using (GraphicsPath shine = new GraphicsPath(FillMode.Alternate))
                                    {
                                        shine.AddRectangle(outer);
                                        using (GraphicsPath shifted = RoundedRectangle(new RectangleF(
                                            bounds.X - offset, bounds.Y - offset, bounds.Width, bounds.Height), radius))
                                            shine.AddPath(shifted, false);
                                        graphics.FillPath(lightBrush, shine);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            graphics.Restore(state);
                        }
                    }
                }
            }
            finally
            {
                graphics.SmoothingMode = smoothing;
            }
        }

        private void DrawPlayerControlButton(Graphics graphics, RectangleF bounds, int action, int settingIndex,
            Plugin.PlayState state, int cornerPercent, int squareCornerRadius, int iconPercent,
            int iconOffsetX, int iconOffsetY, bool hovered)
        {
            // play/pause is not an on/off button: it stays raised and only its icon changes
            bool active = (action == 4 && _muted) || (action == 5 && _equaliserEnabled) ||
                (action == 6 && _scrobbleEnabled) || (action == 7 && (_shuffleEnabled || _autoDjEnabled)) ||
                (action == 8 && _repeatMode != Plugin.RepeatMode.None);
            float cornerRadius = cornerPercent == 0
                ? Math.Min(Math.Min(bounds.Width, bounds.Height) / 2f, squareCornerRadius / _scale)
                : Math.Min(bounds.Width, bounds.Height) * cornerPercent / 200f;
            bool pressed = _pressedPlayerControl == action;
            RectangleF faceBounds = pressed ? ScaleRectangle(bounds, 0.98f) : bounds;
            float faceRadius = Math.Max(0f, cornerRadius - (bounds.Width - faceBounds.Width) / 2f);
            // Equaliser, Last.fm, Shuffle / Auto-DJ and Repeat go back up after a click; being on shows as the face colour
            bool toggleButton = action >= 5 && action <= 8;
            bool sunken = pressed || (active && !toggleButton);
            Color onColor = Color.Empty;
            if (toggleButton && active)
                onColor = Color.FromArgb(255, Color.FromArgb(_settings.PlayerControlOnColors[PlayerControlOnColorSlot(action)]));
            // own face colour chosen for this button (normal state); an "on" toggle button uses its on colour instead
            Color customFace = Color.Empty;
            if (settingIndex >= 0 && settingIndex < _settings.PlayerControlFaceColors.Length &&
                _settings.PlayerControlFaceColors[settingIndex] != 0)
                customFace = Color.FromArgb(255, Color.FromArgb(_settings.PlayerControlFaceColors[settingIndex]));
            Color tint = !onColor.IsEmpty ? onColor : customFace;
            Color faceColor = !tint.IsEmpty
                ? (sunken ? MixColors(tint, Color.Black, 0.12f) : (hovered ? MixColors(tint, Color.White, 0.2f) : tint))
                : (sunken
                    ? Color.FromArgb(196, 196, 196)
                    : (hovered ? Color.FromArgb(242, 242, 242) : Color.FromArgb(224, 224, 224)));
            int buttonStyle = _settings.PlayerBarButtonStyle;
            Color iconColor = Color.FromArgb(70, 70, 70);
            if (buttonStyle == 2)
                iconColor = pressed ? Color.FromArgb(120, 120, 120)
                    : ((active && !toggleButton) ? Color.FromArgb(45, 93, 160)
                    : (hovered ? Color.FromArgb(25, 25, 25) : Color.FromArgb(70, 70, 70)));
            if (settingIndex >= 0 && settingIndex < _settings.PlayerControlIconColorEnabled.Length &&
                _settings.PlayerControlIconColorEnabled[settingIndex])
                iconColor = Color.FromArgb(_settings.PlayerControlIconColors[settingIndex]);
            if (buttonStyle == 1)
            {
                _neumorphFaceColor = tint;
                try { DrawNeumorphicFace(graphics, faceBounds, faceRadius, sunken, hovered); }
                finally { _neumorphFaceColor = Color.Empty; }
            }
            else if (buttonStyle == 0)
            {
                using (GraphicsPath facePath = RoundedRectangle(faceBounds, faceRadius))
                using (SolidBrush face = new SolidBrush(faceColor))
                using (Pen outline = new Pen(Color.FromArgb(180, 180, 180), 1f / _scale))
                {
                    graphics.FillPath(face, facePath);
                    graphics.DrawPath(outline, facePath);
                }
            }
            else if (!tint.IsEmpty)
            {
                // icon-only style has no face of its own: a button with a chosen colour (or an "on" toggle) gets a plain coloured face
                using (GraphicsPath facePath = RoundedRectangle(faceBounds, faceRadius))
                using (SolidBrush face = new SolidBrush(faceColor))
                    graphics.FillPath(face, facePath);
            }

            if (action == 1)
            {
                // the play and the pause icon each have their own centring on top of the shared icon offset
                bool pauseShown = state == Plugin.PlayState.Playing;
                iconOffsetX += pauseShown ? _settings.PauseIconOffsetX : _settings.PlayIconOffsetX;
                iconOffsetY += pauseShown ? _settings.PauseIconOffsetY : _settings.PlayIconOffsetY;
            }
            float iconSize = faceBounds.Width * iconPercent / 100f;
            RectangleF iconBounds = new RectangleF(
                faceBounds.X + (faceBounds.Width - iconSize) / 2f + iconOffsetX / _scale,
                faceBounds.Y + (faceBounds.Height - iconSize) / 2f + iconOffsetY / _scale,
                iconSize, iconSize);
            float iconRound = Math.Max(0, Math.Min(100, _settings.PlayerBarIconRoundness)) / 100f;
            using (SolidBrush icon = new SolidBrush(iconColor))
            using (Pen iconPen = new Pen(iconColor, Math.Max(1.5f / _scale, iconSize * 0.12f))
            {
                StartCap = iconRound > 0f ? LineCap.Round : LineCap.Square,
                EndCap = iconRound > 0f ? LineCap.Round : LineCap.Square,
                LineJoin = iconRound > 0f ? LineJoin.Round : LineJoin.Miter
            })
            {
                int visualState = GetPlayerControlVisualState(action, state);
                Image customIcon = LoadCustomButtonIcon(action, visualState);
                if (customIcon != null)
                {
                    if (settingIndex >= 0 &&
                        settingIndex < _settings.PlayerControlIconColorEnabled.Length &&
                        _settings.PlayerControlIconColorEnabled[settingIndex])
                        DrawTintedIcon(graphics, customIcon, iconBounds, iconColor);
                    else
                        graphics.DrawImage(customIcon, iconBounds);
                }
                else
                {
                    if (settingIndex >= 13)
                        DrawCustomButtonGlyph(graphics, icon, iconPen, iconBounds, action);
                    else
                    switch (settingIndex)
                    {
                    case 0:
                        RectangleF previousTriangle = new RectangleF(
                            iconBounds.X + iconBounds.Width * 0.2f, iconBounds.Y,
                            iconBounds.Width * 0.8f, iconBounds.Height);
                        DrawTransportTriangle(graphics, icon, previousTriangle, false, iconRound);
                        break;
                    case 2:
                        if (state == Plugin.PlayState.Playing)
                        {
                            FillRoundedBar(graphics, icon, new RectangleF(iconBounds.X + iconBounds.Width * 0.14f,
                                iconBounds.Y, iconBounds.Width * 0.24f, iconBounds.Height), iconRound);
                            FillRoundedBar(graphics, icon, new RectangleF(iconBounds.X + iconBounds.Width * 0.62f,
                                iconBounds.Y, iconBounds.Width * 0.24f, iconBounds.Height), iconRound);
                        }
                        else
                            DrawTransportTriangle(graphics, icon, iconBounds, true, iconRound);
                        break;
                    case 3:
                        float stopSize = iconSize * 0.68f;
                        FillRoundedBar(graphics, icon, new RectangleF(
                            iconBounds.X + (iconBounds.Width - stopSize) / 2f,
                            iconBounds.Y + (iconBounds.Height - stopSize) / 2f,
                            stopSize, stopSize), iconRound * 0.5f);
                        break;
                    case 5:
                        RectangleF nextTriangle = new RectangleF(iconBounds.X, iconBounds.Y,
                            iconBounds.Width * 0.8f, iconBounds.Height);
                        DrawTransportTriangle(graphics, icon, nextTriangle, true, iconRound);
                        break;
                    case 6:
                        // speaker with three sound waves (Apple Music style); muted: the speaker with an X beside it.
                        // Corners and line ends follow the icon roundness setting.
                        FillRoundedPolygon(graphics, icon, new[]
                        {
                            new PointF(iconBounds.Left + iconBounds.Width * 0.04f, iconBounds.Top + iconBounds.Height * 0.36f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.22f, iconBounds.Top + iconBounds.Height * 0.36f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.46f, iconBounds.Top + iconBounds.Height * 0.14f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.46f, iconBounds.Top + iconBounds.Height * 0.86f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.22f, iconBounds.Top + iconBounds.Height * 0.64f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.04f, iconBounds.Top + iconBounds.Height * 0.64f)
                        }, Math.Min(2.2f, iconRound * 2f));
                        if (_muted)
                        {
                            float crossX = iconBounds.Left + iconBounds.Width * 0.76f;
                            float crossY = iconBounds.Top + iconBounds.Height * 0.5f;
                            float crossHalf = iconBounds.Width * 0.14f;
                            graphics.DrawLine(iconPen, crossX - crossHalf, crossY - crossHalf, crossX + crossHalf, crossY + crossHalf);
                            graphics.DrawLine(iconPen, crossX - crossHalf, crossY + crossHalf, crossX + crossHalf, crossY - crossHalf);
                        }
                        else
                        {
                            using (Pen wavePen = new Pen(iconColor, Math.Max(1.4f / _scale, iconSize * 0.085f))
                            {
                                StartCap = iconRound > 0f ? LineCap.Round : LineCap.Flat,
                                EndCap = iconRound > 0f ? LineCap.Round : LineCap.Flat
                            })
                            {
                                float waveCenterX = iconBounds.Left + iconBounds.Width * 0.44f;
                                float waveCenterY = iconBounds.Top + iconBounds.Height * 0.5f;
                                foreach (float waveRadius in new[] { 0.16f, 0.29f, 0.42f })
                                {
                                    float radius = iconBounds.Width * waveRadius;
                                    graphics.DrawArc(wavePen, waveCenterX - radius, waveCenterY - radius,
                                        radius * 2f, radius * 2f, -42f, 84f);
                                }
                            }
                        }
                        break;
                    case 7:
                        DrawEqualiserIcon(graphics, icon, iconBounds, iconRound);
                        break;
                    case 8:
                        DrawScrobbleIcon(graphics, icon, iconPen, iconBounds, iconRound);
                        break;
                    case 9:
                        if (visualState == 2)
                            DrawAutoDjIcon(graphics, icon, iconPen, iconBounds, iconRound);
                        else
                            DrawShuffleIcon(graphics, icon, iconPen, iconBounds, iconRound, visualState == 1);
                        break;
                    case 10:
                        DrawRepeatIcon(graphics, icon, iconPen, iconBounds, iconRound, visualState == 2);
                        break;
                    case 11:
                        graphics.DrawRectangle(iconPen, iconBounds.Left + iconSize * 0.12f,
                            iconBounds.Top + iconSize * 0.16f, iconSize * 0.76f, iconSize * 0.62f);
                        graphics.DrawLine(iconPen, iconBounds.Left + iconSize * 0.38f,
                            iconBounds.Bottom - iconSize * 0.08f,
                            iconBounds.Right - iconSize * 0.38f, iconBounds.Bottom - iconSize * 0.08f);
                        break;
                    case 12:
                        graphics.DrawRectangle(iconPen, iconBounds.Left + iconSize * 0.12f,
                            iconBounds.Top + iconSize * 0.12f, iconSize * 0.76f, iconSize * 0.76f);
                        graphics.FillEllipse(icon, iconBounds.Left + iconSize * 0.58f,
                            iconBounds.Top + iconSize * 0.22f, iconSize * 0.16f, iconSize * 0.16f);
                        graphics.DrawLine(iconPen, iconBounds.Left + iconSize * 0.18f,
                            iconBounds.Bottom - iconSize * 0.18f,
                            iconBounds.Left + iconSize * 0.48f, iconBounds.Top + iconSize * 0.5f);
                        graphics.DrawLine(iconPen, iconBounds.Left + iconSize * 0.48f,
                            iconBounds.Top + iconSize * 0.5f,
                            iconBounds.Left + iconSize * 0.68f, iconBounds.Bottom - iconSize * 0.18f);
                        break;
                }

                    if (settingIndex == 0 || settingIndex == 5)
                    {
                        // the bar is shorter and thicker than the triangle's height
                        float lineX = settingIndex == 0
                            ? iconBounds.X + iconBounds.Width * 0.1f
                            : iconBounds.Right - iconBounds.Width * 0.1f;
                        float lineHeight = iconBounds.Height * 0.7f;
                        float lineTop = iconBounds.Y + (iconBounds.Height - lineHeight) / 2f;
                        using (Pen barPen = new Pen(iconColor, iconPen.Width * 1.6f)
                        {
                            StartCap = iconPen.StartCap,
                            EndCap = iconPen.EndCap
                        })
                            graphics.DrawLine(barPen, lineX, lineTop, lineX, lineTop + lineHeight);
                    }
                }
            }
        }

        /// <summary>Colour slot (PlayerControlOnColors) of a toggle button in its current state.</summary>
        private int PlayerControlOnColorSlot(int action)
        {
            switch (action)
            {
                case 5: return 0;
                case 6: return 1;
                case 7: return _autoDjEnabled ? 3 : 2;
                default: return _repeatMode == Plugin.RepeatMode.One ? 5 : 4;
            }
        }

        private static PointF IconPoint(RectangleF bounds, float x, float y)
        {
            return new PointF(bounds.Left + bounds.Width * x, bounds.Top + bounds.Height * y);
        }

        /// <summary>Equaliser: mirrored bars, the outer ones are dots. Corners follow the icon roundness.</summary>
        private static void DrawEqualiserIcon(Graphics graphics, Brush brush, RectangleF bounds, float round)
        {
            float[] heights = { 0.09f, 0.26f, 0.58f, 0.36f, 0.94f, 0.36f, 0.58f, 0.26f, 0.09f };
            float barWidth = bounds.Width * 0.075f;
            float step = bounds.Width * 0.114f;
            float left = bounds.Left + bounds.Width / 2f - step * 4f;
            for (int i = 0; i < heights.Length; i++)
            {
                float height = bounds.Height * heights[i] * 0.92f;
                FillRoundedBar(graphics, brush, new RectangleF(left + i * step - barWidth / 2f,
                    bounds.Top + (bounds.Height - height) / 2f, barWidth, height), round);
            }
        }

        /// <summary>Scrobbling: a note inside a circular arrow (a generic symbol, not a brand logo).</summary>
        private static void DrawScrobbleIcon(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, float round)
        {
            float s = bounds.Width;
            RectangleF ring = new RectangleF(bounds.Left + s * 0.10f, bounds.Top + s * 0.10f, s * 0.80f, s * 0.80f);
            const float startAngle = -50f;
            const float sweep = 275f;
            using (Pen ringPen = (Pen)pen.Clone())
            {
                ringPen.Width = s * 0.10f;
                graphics.DrawArc(ringPen, ring, startAngle, sweep);
            }
            double theta = (startAngle + sweep) * Math.PI / 180.0;
            float cx = ring.Left + ring.Width / 2f;
            float cy = ring.Top + ring.Height / 2f;
            float radius = ring.Width / 2f;
            PointF end = new PointF(cx + radius * (float)Math.Cos(theta), cy + radius * (float)Math.Sin(theta));
            PointF tangent = new PointF(-(float)Math.Sin(theta), (float)Math.Cos(theta));
            PointF normal = new PointF((float)Math.Cos(theta), (float)Math.Sin(theta));
            float headLength = s * 0.17f;
            float headHalf = s * 0.14f;
            FillRoundedPolygon(graphics, brush, new[]
            {
                new PointF(end.X + normal.X * headHalf, end.Y + normal.Y * headHalf),
                new PointF(end.X + tangent.X * headLength, end.Y + tangent.Y * headLength),
                new PointF(end.X - normal.X * headHalf, end.Y - normal.Y * headHalf)
            }, round);
            using (Pen notePen = (Pen)pen.Clone())
            {
                notePen.Width = s * 0.07f;
                graphics.FillEllipse(brush, bounds.Left + s * 0.30f, bounds.Top + s * 0.53f, s * 0.21f, s * 0.16f);
                graphics.DrawLine(notePen, IconPoint(bounds, 0.485f, 0.61f), IconPoint(bounds, 0.485f, 0.30f));
                graphics.DrawBezier(notePen, IconPoint(bounds, 0.485f, 0.30f), IconPoint(bounds, 0.58f, 0.30f),
                    IconPoint(bounds, 0.67f, 0.37f), IconPoint(bounds, 0.67f, 0.48f));
            }
        }

        private static void FillArrowHead(Graphics graphics, Brush brush, RectangleF bounds, float baseX, float tipX,
            float y, float half, float round)
        {
            FillRoundedPolygon(graphics, brush, new[]
            {
                IconPoint(bounds, baseX, y - half), IconPoint(bounds, tipX, y), IconPoint(bounds, baseX, y + half)
            }, round);
        }

        /// <summary>Shuffle off: two straight arrows. Shuffle on: two crossing arrows with smooth curves.</summary>
        private static void DrawShuffleIcon(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, float round,
            bool crossing)
        {
            const float headBase = 0.74f;
            const float headTip = 0.97f;
            const float headHalf = 0.17f;
            if (!crossing)
            {
                foreach (float y in new[] { 0.30f, 0.70f })
                {
                    graphics.DrawLine(pen, IconPoint(bounds, 0.06f, y), IconPoint(bounds, headBase + 0.03f, y));
                    FillArrowHead(graphics, brush, bounds, headBase, headTip, y, headHalf, round);
                }
                return;
            }
            const float topY = 0.28f;
            const float bottomY = 0.72f;
            using (GraphicsPath down = new GraphicsPath())
            using (GraphicsPath up = new GraphicsPath())
            {
                down.AddLine(IconPoint(bounds, 0.06f, topY), IconPoint(bounds, 0.22f, topY));
                down.AddBezier(IconPoint(bounds, 0.22f, topY), IconPoint(bounds, 0.48f, topY),
                    IconPoint(bounds, 0.42f, bottomY), IconPoint(bounds, 0.66f, bottomY));
                down.AddLine(IconPoint(bounds, 0.66f, bottomY), IconPoint(bounds, headBase + 0.03f, bottomY));
                up.AddLine(IconPoint(bounds, 0.06f, bottomY), IconPoint(bounds, 0.22f, bottomY));
                up.AddBezier(IconPoint(bounds, 0.22f, bottomY), IconPoint(bounds, 0.48f, bottomY),
                    IconPoint(bounds, 0.42f, topY), IconPoint(bounds, 0.66f, topY));
                up.AddLine(IconPoint(bounds, 0.66f, topY), IconPoint(bounds, headBase + 0.03f, topY));
                // the rising line passes under the falling one: a small gap around the crossing
                GraphicsState state = graphics.Save();
                using (GraphicsPath gap = (GraphicsPath)down.Clone())
                using (Pen gapPen = new Pen(Color.Black, pen.Width * 2.2f))
                {
                    gap.Widen(gapPen);
                    graphics.SetClip(gap, CombineMode.Exclude);
                    graphics.DrawPath(pen, up);
                }
                graphics.Restore(state);
                graphics.DrawPath(pen, down);
            }
            FillArrowHead(graphics, brush, bounds, headBase, headTip, topY, headHalf, round);
            FillArrowHead(graphics, brush, bounds, headBase, headTip, bottomY, headHalf, round);
        }

        /// <summary>Repeat: two loop arrows with smooth curved corners (wider curve with more icon roundness); "1" for repeat one.</summary>
        private static void DrawRepeatIcon(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, float round,
            bool one)
        {
            float s = bounds.Width;
            float corner = s * (0.16f + 0.12f * round);
            const float left = 0.12f;
            const float right = 0.88f;
            const float topY = 0.28f;
            const float bottomY = 0.72f;
            const float headLength = 0.24f;
            const float headHalf = 0.17f;
            float x0 = bounds.Left + s * left;
            float x1 = bounds.Left + s * right;
            float yTop = bounds.Top + bounds.Height * topY;
            float yBottom = bounds.Top + bounds.Height * bottomY;
            using (GraphicsPath top = new GraphicsPath())
            {
                top.AddLine(x0, bounds.Top + bounds.Height * 0.58f, x0, yTop + corner);
                top.AddArc(x0, yTop, corner * 2f, corner * 2f, 180f, 90f);
                top.AddLine(x0 + corner, yTop, bounds.Left + s * (right - headLength + 0.03f), yTop);
                graphics.DrawPath(pen, top);
            }
            FillArrowHead(graphics, brush, bounds, right - headLength, right, topY, headHalf, round);
            using (GraphicsPath bottom = new GraphicsPath())
            {
                bottom.AddLine(x1, bounds.Top + bounds.Height * 0.42f, x1, yBottom - corner);
                bottom.AddArc(x1 - corner * 2f, yBottom - corner * 2f, corner * 2f, corner * 2f, 0f, 90f);
                bottom.AddLine(x1 - corner, yBottom, bounds.Left + s * (left + headLength - 0.03f), yBottom);
                graphics.DrawPath(pen, bottom);
            }
            FillArrowHead(graphics, brush, bounds, left + headLength, left, bottomY, headHalf, round);
            if (one)
            {
                using (Font font = new Font("Segoe UI", s * 0.36f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                    graphics.DrawString("1", font, brush, new RectangleF(bounds.Left,
                        bounds.Top + bounds.Height * 0.31f, s, bounds.Height * 0.40f), format);
            }
        }

        /// <summary>Auto-DJ: a record with headphones; the grooves and the label are cut out of the record.</summary>
        private static void DrawAutoDjIcon(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, float round)
        {
            float s = bounds.Width;
            float cx = bounds.Left + s * 0.5f;
            float cy = bounds.Top + bounds.Height * 0.57f;
            float radius = s * 0.30f;
            using (Pen band = new Pen(pen.Color, s * 0.075f) { StartCap = pen.StartCap, EndCap = pen.EndCap })
                graphics.DrawArc(band, bounds.Left + s * 0.15f, bounds.Top + bounds.Height * 0.05f,
                    s * 0.70f, s * 0.70f, 180f, 180f);
            float cupRadius = s * (0.02f + 0.05f * round);
            foreach (float cupX in new[] { 0.05f, 0.81f })
                using (GraphicsPath cup = RoundedRectangle(new RectangleF(bounds.Left + s * cupX,
                    bounds.Top + bounds.Height * 0.38f, s * 0.14f, bounds.Height * 0.34f), cupRadius))
                    graphics.FillPath(brush, cup);
            GraphicsState state = graphics.Save();
            using (GraphicsPath holes = new GraphicsPath())
            {
                foreach (float grooveRadius in new[] { 0.235f, 0.19f })
                    foreach (float startAngle in new[] { 200f, -25f, 80f })
                    {
                        holes.StartFigure();
                        holes.AddArc(cx - s * grooveRadius, cy - s * grooveRadius,
                            s * grooveRadius * 2f, s * grooveRadius * 2f, startAngle, 48f);
                    }
                using (Pen grooveWidth = new Pen(Color.Black, s * 0.022f))
                    holes.Widen(grooveWidth);
                holes.FillMode = FillMode.Winding;
                holes.AddEllipse(cx - s * 0.09f, cy - s * 0.09f, s * 0.18f, s * 0.18f);
                graphics.SetClip(holes, CombineMode.Exclude);
                graphics.FillEllipse(brush, cx - radius, cy - radius, radius * 2f, radius * 2f);
            }
            graphics.Restore(state);
            graphics.FillEllipse(brush, cx - s * 0.022f, cy - s * 0.022f, s * 0.044f, s * 0.044f);
        }

        /// <summary>Icon of a custom button without an own image: the first letter of its name, or a star.</summary>
        private void DrawCustomButtonGlyph(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, int action)
        {
            string name = action >= 14 && action < 24 ? _settings.CustomButtonNames[action - 14] : null;
            if (!string.IsNullOrWhiteSpace(name))
            {
                using (Font font = new Font("Segoe UI", bounds.Height * 0.8f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                    graphics.DrawString(name.Trim().Substring(0, 1).ToUpperInvariant(), font, brush, bounds, format);
                return;
            }
            PointF center = new PointF(bounds.Left + bounds.Width / 2f, bounds.Top + bounds.Height / 2f);
            float outer = bounds.Width * 0.5f;
            float inner = outer * 0.42f;
            PointF[] star = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angle = -Math.PI / 2d + i * Math.PI / 5d;
                float radius = i % 2 == 0 ? outer : inner;
                star[i] = new PointF(center.X + (float)Math.Cos(angle) * radius,
                    center.Y + (float)Math.Sin(angle) * radius);
            }
            graphics.FillPolygon(brush, star);
        }

        private int GetPlayerControlVisualState(int action, Plugin.PlayState playState)
        {
            switch (action)
            {
                case 1: return playState == Plugin.PlayState.Playing ? 1 : 0;
                case 4: return _muted ? 1 : 0;
                case 5: return _equaliserEnabled ? 1 : 0;
                case 6: return _scrobbleEnabled ? 1 : 0;
                case 7: return _autoDjEnabled ? 2 : (_shuffleEnabled ? 1 : 0);
                case 8: return _repeatMode == Plugin.RepeatMode.One ? 2 :
                    _repeatMode == Plugin.RepeatMode.All ? 1 : 0;
                default: return 0;
            }
        }

        private Image LoadCustomButtonIcon(int action, int state)
        {
            if (action < 0 || action >= _settings.PlayerControlCustomIcons.Length)
                return null;
            string path = state >= 0 && state < 3
                ? _settings.PlayerControlStateCustomIcons[action * 3 + state]
                : null;
            if (string.IsNullOrWhiteSpace(path))
                path = _settings.PlayerControlCustomIcons[action];
            if (string.IsNullOrWhiteSpace(path))
                return null;
            Image image;
            if (_customButtonIconCache.TryGetValue(path, out image))
                return image;
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException("The selected icon file no longer exists.", path);
                using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image source = Image.FromStream(stream))
                    image = new Bitmap(source);
                _customButtonIconCache.Add(path, image);
                return image;
            }
            catch (Exception ex)
            {
                if (_customButtonIconFailures.Add(path))
                    TraceArtworkError("load custom player icon", ex);
                return null;
            }
        }

        private static void DrawTransportTriangle(Graphics graphics, Brush brush, RectangleF bounds, bool pointsRight,
            float roundness = 0f)
        {
            PointF[] triangle = pointsRight
                ? new[] { new PointF(bounds.Left, bounds.Top), new PointF(bounds.Right, bounds.Top + bounds.Height / 2f), new PointF(bounds.Left, bounds.Bottom) }
                : new[] { new PointF(bounds.Right, bounds.Top), new PointF(bounds.Left, bounds.Top + bounds.Height / 2f), new PointF(bounds.Right, bounds.Bottom) };
            FillRoundedPolygon(graphics, brush, triangle, roundness);
        }

        /// <summary>Filled bar or square; roundness 0 = square corners, 1 = fully rounded ends.</summary>
        private static void FillRoundedBar(Graphics graphics, Brush brush, RectangleF bounds, float roundness)
        {
            if (roundness <= 0f)
            {
                graphics.FillRectangle(brush, bounds);
                return;
            }
            using (GraphicsPath path = RoundedRectangle(bounds, Math.Min(bounds.Width, bounds.Height) / 2f * roundness))
                graphics.FillPath(brush, path);
        }

        /// <summary>
        /// Filled polygon whose corners are rounded: each corner is cut back along both of its edges and joined with
        /// a smooth curve. Roundness 0 draws the plain polygon (the original sharp look).
        /// </summary>
        private static void FillRoundedPolygon(Graphics graphics, Brush brush, PointF[] points, float roundness)
        {
            if (roundness <= 0f || points.Length < 3)
            {
                graphics.FillPolygon(brush, points);
                return;
            }
            int count = points.Length;
            PointF[] start = new PointF[count];
            PointF[] end = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                PointF corner = points[i];
                PointF previous = points[(i + count - 1) % count];
                PointF next = points[(i + 1) % count];
                float toPrevious = (float)Math.Sqrt((previous.X - corner.X) * (previous.X - corner.X) +
                    (previous.Y - corner.Y) * (previous.Y - corner.Y));
                float toNext = (float)Math.Sqrt((next.X - corner.X) * (next.X - corner.X) +
                    (next.Y - corner.Y) * (next.Y - corner.Y));
                float shortest = Math.Max(0.0001f, Math.Min(toPrevious, toNext));
                float cut = roundness * 0.34f * shortest;
                cut = Math.Min(cut, 0.45f * Math.Min(toPrevious, toNext));
                start[i] = new PointF(corner.X + (previous.X - corner.X) * cut / Math.Max(0.0001f, toPrevious),
                    corner.Y + (previous.Y - corner.Y) * cut / Math.Max(0.0001f, toPrevious));
                end[i] = new PointF(corner.X + (next.X - corner.X) * cut / Math.Max(0.0001f, toNext),
                    corner.Y + (next.Y - corner.Y) * cut / Math.Max(0.0001f, toNext));
            }
            using (GraphicsPath path = new GraphicsPath())
            {
                for (int i = 0; i < count; i++)
                {
                    PointF corner = points[i];
                    PointF control1 = new PointF(start[i].X + (corner.X - start[i].X) * 0.66f,
                        start[i].Y + (corner.Y - start[i].Y) * 0.66f);
                    PointF control2 = new PointF(end[i].X + (corner.X - end[i].X) * 0.66f,
                        end[i].Y + (corner.Y - end[i].Y) * 0.66f);
                    if (i > 0)
                        path.AddLine(end[i - 1], start[i]);
                    path.AddBezier(start[i], control1, control2, end[i]);
                }
                path.CloseFigure();
                graphics.FillPath(brush, path);
            }
        }

        private static RectangleF ScaleRectangle(RectangleF bounds, float scale)
        {
            float width = bounds.Width * scale;
            float height = bounds.Height * scale;
            return new RectangleF(bounds.X + (bounds.Width - width) / 2f,
                bounds.Y + (bounds.Height - height) / 2f, width, height);
        }

        private void DrawVolumeSlider(Graphics graphics, RectangleF bounds)
        {
            RectangleF trackBounds = GetVolumeTrackBounds(bounds);
            float sliderLeft = trackBounds.Left;
            float sliderRight = trackBounds.Right;
            float trackY = bounds.Top + bounds.Height / 2f;
            float trackWidth = Math.Max(1f / _scale, sliderRight - sliderLeft);
            float shownLevel = GetVolumeShownLevel();
            float filledWidth = trackWidth * shownLevel / 100f;
            float thicknessPx = Math.Max(2, _settings.VolumeSliderThickness);
            float trackThickness = thicknessPx / _scale;
            if (_settings.VolumeSliderNeumorphic)
            {
                DrawNeumorphicSlider(graphics, new RectangleF(sliderLeft, bounds.Top, trackWidth, bounds.Height),
                    shownLevel / 100f, thicknessPx, Math.Max(16f, thicknessPx * 2.7f),
                    _settings.VolumeKnobColorArgb != 0
                        ? Color.FromArgb(255, Color.FromArgb(_settings.VolumeKnobColorArgb)) : Color.Empty);
                return;
            }
            using (Pen track = new Pen(Color.FromArgb(165, 165, 165), trackThickness))
            using (Pen filled = new Pen(Color.FromArgb(85, 85, 85), trackThickness))
            using (SolidBrush thumb = new SolidBrush(Color.FromArgb(70, 70, 70)))
            {
                track.StartCap = LineCap.Round;
                track.EndCap = LineCap.Round;
                filled.StartCap = LineCap.Round;
                filled.EndCap = LineCap.Round;
                graphics.DrawLine(track, sliderLeft, trackY, sliderRight, trackY);
                graphics.DrawLine(filled, sliderLeft, trackY, sliderLeft + filledWidth, trackY);
                float thumbSize = Math.Max(12f, thicknessPx * 2f) / _scale;
                graphics.FillEllipse(thumb, sliderLeft + filledWidth - thumbSize / 2f,
                    trackY - thumbSize / 2f, thumbSize, thumbSize);
            }
        }

        private RectangleF GetVolumeTrackBounds(RectangleF bounds)
        {
            float inset = 10f / _scale;
            return new RectangleF(bounds.Left + inset, bounds.Top,
                Math.Max(1f / _scale, bounds.Width - inset * 2f), bounds.Height);
        }

        /// <summary>The volume the slider shows right now: 0 while muted, with a short slide when mute changes.</summary>
        private float GetVolumeShownLevel()
        {
            float target = _muted ? 0f : _volumeLevel;
            if (!_volumeSlideActive)
                return target;
            double progress = (DateTime.UtcNow - _volumeSlideStart).TotalMilliseconds / 320.0;
            if (progress >= 1.0)
            {
                _volumeSlideActive = false;
                return target;
            }
            double eased = 1.0 - Math.Pow(1.0 - Math.Max(0.0, progress), 3.0);
            return _volumeSlideFrom + (target - _volumeSlideFrom) * (float)eased;
        }

        /// <summary>Starts the knob slide from wherever it is now (call right after the mute state changed).</summary>
        private void StartVolumeSlide(bool wasMuted)
        {
            _volumeSlideFrom = wasMuted ? 0f : _volumeLevel;
            _volumeSlideStart = DateTime.UtcNow;
            _volumeSlideActive = true;
            if (!_volumeSlideTimer.Enabled)
                _volumeSlideTimer.Start();
        }

        private void SetVolumeDisplayLevel(float volume)
        {
            _volumeLevel = ClampVolume(volume);
        }

        private static float ClampVolume(float volume)
        {
            if (float.IsNaN(volume) || float.IsInfinity(volume))
                return 0f;
            return Math.Max(0f, Math.Min(100f, volume));
        }


        /// <summary>
        /// The modes the wheel button steps through, in the configured running order. The virtual-tag slot expands
        /// to one entry per selected virtual tag (mode numbers 3, 4, ...). Never empty.
        /// </summary>




        private void DrawPlayerRating(Graphics graphics, RectangleF bounds)
        {
            float starSize = bounds.Height;
            float outerRadius = starSize * 0.46f;
            float innerRadius = starSize / 4.5f;
            for (int i = 0; i < 5; i++)
            {
                int starPosition = i;
                RectangleF starBounds = new RectangleF(bounds.Left + starPosition * starSize,
                    bounds.Top, starSize, starSize);
                using (GraphicsPath star = new GraphicsPath())
                using (SolidBrush empty = new SolidBrush(Color.FromArgb(_settings.RatingEmptyArgb)))
                using (SolidBrush filled = new SolidBrush(Color.FromArgb(_settings.RatingFilledArgb)))
                using (Pen edge = new Pen(Color.FromArgb(80, 90, 90, 90), 0.75f / _scale))
                {
                    star.AddPolygon(StarPoints(starBounds.X + starSize / 2f,
                        starBounds.Y + starSize / 2f, outerRadius, innerRadius));
                    graphics.FillPath(empty, star);
                    if (_ratingStars > i)
                    {
                        GraphicsState state = graphics.Save();
                        float fill = Math.Min(1f, _ratingStars - i);
                        graphics.SetClip(new RectangleF(starBounds.Left, starBounds.Top,
                            starBounds.Width * fill, starBounds.Height));
                        graphics.FillPath(filled, star);
                        graphics.Restore(state);
                    }
                    graphics.DrawPath(edge, star);
                }
            }
        }

        private Image LoadArtwork()
        {
            string path = _artworkPath;
            if (string.IsNullOrWhiteSpace(path))
                return null;

            Uri uri;
            if (Uri.TryCreate(path, UriKind.Absolute, out uri) && uri.IsFile)
                path = uri.LocalPath;
            if (!File.Exists(path))
                return null;

            Image image;
            if (_imageCache.TryGetValue(path, out image))
                return image;
            try
            {
                using (Image source = Image.FromFile(path))
                    image = new Bitmap(source);
                _imageCache[path] = image;
                return image;
            }
            catch (Exception ex)
            {
                TraceArtworkError("artwork image", ex);
                return null;
            }
        }



        private static float ParseRating(string value)
        {
            float rating;
            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out rating) &&
                !float.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out rating))
                return 0;
            if (rating == 10f)
                return 0.5f;
            if (rating <= 5f)
                return Math.Max(0f, Math.Min(5f, rating));
            if (rating <= 10f)
                return rating / 2f;
            return Math.Max(0f, Math.Min(5f, rating / 20f));
        }

        private void HandleMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _scale <= 0f)
                return;

            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            for (int i = 0; i < _playerControlBounds.Length; i++)
            {
                if (!_playerControlBounds[i].Contains(point))
                    continue;
                _pressedPlayerControl = i;
                _pressedLoudnessCell = i == 35 ? FindLoudnessCell(point) : -1;
                Capture = true;
                Invalidate();
                return;
            }

            if (_settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point))
            {
                _draggingVolume = true;
                Capture = true;
                SetVolumeFromPoint(point);
                return;
            }
        }

        private void HandleMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            bool hadPressedButton = _pressedPlayerControl >= 0;
            bool wasDraggingVolume = _draggingVolume;
            _pressedPlayerControl = -1;
            _pressedLoudnessCell = -1;
            _draggingVolume = false;
            if (hadPressedButton || wasDraggingVolume)
            {
                Capture = false;
                Invalidate();
            }
        }

        private void SetVolumeFromPoint(PointF point)
        {
            if (_volumeSliderBounds.Width <= 0f)
                return;
            RectangleF trackBounds = GetVolumeTrackBounds(_volumeSliderBounds);
            float progress = Math.Max(0f, Math.Min(1f, (point.X - trackBounds.Left) /
                Math.Max(1f / _scale, trackBounds.Width)));
            SetVolumeValue(progress * 100f);
        }

        private void SetVolumeValue(float volume)
        {
            if (_api.Player_SetVolume == null)
            {
                if (!_volumeApiUnavailableLogged)
                {
                    _volumeApiUnavailableLogged = true;
                    TraceArtworkError("set volume",
                        new InvalidOperationException("MusicBee's volume control API is unavailable."));
                }
                return;
            }

            volume = ClampVolume(volume);
            try
            {
                float apiVolume = _volumeApiRangeKnown && _volumeApiUsesUnitRange
                    ? volume / 100f : volume;
                if (!_api.Player_SetVolume(apiVolume))
                    TraceArtworkError("set volume", new InvalidOperationException("MusicBee rejected the requested volume."));
                else
                {
                    _volumeApiUnavailableLogged = false;
                    if (_muted && _api.Player_SetMute != null)
                    {
                        // moving the slider while muted unmutes; the knob follows the pointer at once
                        try
                        {
                            if (_api.Player_SetMute(false))
                            {
                                _muted = false;
                                _volumeMutedSeen = false;
                            }
                        }
                        catch (Exception muteEx) { TraceArtworkError("unmute from volume slider", muteEx); }
                    }
                    _volumeSlideActive = false;
                    SetVolumeDisplayLevel(volume);
                    _volumeSetUntil = DateTime.UtcNow.AddMilliseconds(600);
                    Invalidate();
                }
            }
            catch (Exception ex)
            {
                TraceArtworkError("set volume", ex);
            }
        }

        private void InvokePlayerControl(int index)
        {
            try
            {
                bool succeeded;
                switch (index)
                {
                    case 0:
                        succeeded = _api.Player_PlayPreviousTrack != null && _api.Player_PlayPreviousTrack();
                        break;
                    case 1:
                        succeeded = _api.Player_PlayPause != null && _api.Player_PlayPause();
                        break;
                    case 2:
                        succeeded = _api.Player_Stop != null && _api.Player_Stop();
                        break;
                    case 3:
                        succeeded = _api.Player_PlayNextTrack != null && _api.Player_PlayNextTrack();
                        break;
                    case 4:
                        ToggleMute();
                        return;
                    case 5:
                        ToggleEqualiser();
                        return;
                    case 6:
                        ToggleScrobbling();
                        return;
                    case 7:
                        CycleShuffleAutoDj();
                        return;
                    case 8:
                        CycleRepeat();
                        return;
                    case 10:
                        ShowLargeArtwork();
                        return;
                    default:
                        if (index >= 14 && index < 24)
                            InvokeCustomButton(index - 14);
                        return;
                }

                if (!succeeded)
                    TraceArtworkError("player control", new InvalidOperationException("MusicBee rejected the transport command."));
                Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("player control", ex);
            }
        }

        private void InvokeCustomButton(int c)
        {
            int type = _settings.CustomButtonActionTypes[c];
            string value = _settings.CustomButtonActionValues[c];
            if (type != 1 || string.IsNullOrWhiteSpace(value))
                return;
            bool ok = Plugin.SendKeyboardShortcut(value);
            if (!ok)
                TraceArtworkError("custom button " + (c + 1).ToString(CultureInfo.InvariantCulture),
                    new InvalidOperationException("The action '" + value + "' could not be run."));
        }

        private void ToggleEqualiser()
        {
            if (_api.Player_GetEqualiserEnabled == null || _api.Player_SetEqualiserEnabled == null)
            {
                TraceArtworkError("toggle equaliser",
                    new InvalidOperationException("MusicBee's equaliser control API is unavailable."));
                return;
            }
            try
            {
                bool enabled = !_api.Player_GetEqualiserEnabled();
                if (!_api.Player_SetEqualiserEnabled(enabled))
                    throw new InvalidOperationException("MusicBee rejected the equaliser state change.");
                _equaliserEnabled = enabled;
                if (_api.Player_ShowEqualiser != null && !_api.Player_ShowEqualiser())
                    TraceArtworkError("show equaliser",
                        new InvalidOperationException("MusicBee could not show the equaliser window."));
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("toggle equaliser", ex); }
        }

        private void ToggleScrobbling()
        {
            if (_api.Player_GetScrobbleEnabled == null || _api.Player_SetScrobbleEnabled == null)
            {
                TraceArtworkError("toggle Last.fm scrobbling",
                    new InvalidOperationException("MusicBee's scrobbling control API is unavailable."));
                return;
            }
            try
            {
                bool enabled = !_api.Player_GetScrobbleEnabled();
                if (!_api.Player_SetScrobbleEnabled(enabled))
                    throw new InvalidOperationException("MusicBee rejected the scrobbling state change.");
                _scrobbleEnabled = enabled;
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("toggle Last.fm scrobbling", ex); }
        }

        private void CycleShuffleAutoDj()
        {
            try
            {
                bool autoDj = _api.Player_GetAutoDjEnabled != null && _api.Player_GetAutoDjEnabled();
                bool shuffle = _api.Player_GetShuffle != null && _api.Player_GetShuffle();
                if (autoDj)
                {
                    if (_api.Player_EndAutoDj == null || !_api.Player_EndAutoDj())
                        throw new InvalidOperationException("MusicBee rejected the Auto-DJ stop command.");
                    if (_api.Player_SetShuffle != null && !_api.Player_SetShuffle(false))
                        throw new InvalidOperationException("MusicBee rejected the shuffle state change.");
                    _autoDjEnabled = false;
                    _shuffleEnabled = false;
                }
                else if (shuffle)
                {
                    if (_api.Player_SetShuffle == null || !_api.Player_SetShuffle(false))
                        throw new InvalidOperationException("MusicBee rejected the shuffle state change.");
                    if (_api.Player_StartAutoDj == null || !_api.Player_StartAutoDj())
                        throw new InvalidOperationException("MusicBee rejected the Auto-DJ start command.");
                    _shuffleEnabled = false;
                    _autoDjEnabled = true;
                }
                else
                {
                    if (_api.Player_SetShuffle == null || !_api.Player_SetShuffle(true))
                        throw new InvalidOperationException("MusicBee rejected the shuffle state change.");
                    _shuffleEnabled = true;
                    _autoDjEnabled = false;
                }
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("cycle shuffle and Auto-DJ", ex); }
        }

        private void CycleRepeat()
        {
            if (_api.Player_SetRepeat == null)
            {
                TraceArtworkError("cycle repeat",
                    new InvalidOperationException("MusicBee's repeat control API is unavailable."));
                return;
            }
            try
            {
                Plugin.RepeatMode next = _api.Player_GetRepeat == null
                    ? Plugin.RepeatMode.All
                    : _api.Player_GetRepeat() == Plugin.RepeatMode.None ? Plugin.RepeatMode.All
                    : _api.Player_GetRepeat() == Plugin.RepeatMode.All ? Plugin.RepeatMode.One
                    : Plugin.RepeatMode.None;
                if (!_api.Player_SetRepeat(next))
                    throw new InvalidOperationException("MusicBee rejected the repeat mode change.");
                _repeatMode = next;
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("cycle repeat", ex); }
        }

        /// <summary>
        /// Pop-up window with per-pixel transparency (layered window): the soft shadows fade out into whatever is
        /// behind it, with no square background. Its content comes from a bitmap via UpdateLayeredWindow.
        /// </summary>
        private sealed class LayeredPopupForm : Form
        {
            private const int WsExLayered = 0x00080000;
            private const int UlwAlpha = 2;

            [StructLayout(LayoutKind.Sequential)]
            private struct NativePoint { public int X, Y; }
            [StructLayout(LayoutKind.Sequential)]
            private struct NativeSize { public int Cx, Cy; }
            [StructLayout(LayoutKind.Sequential)]
            private struct BlendFunction { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref NativePoint pptDst,
                ref NativeSize psize, IntPtr hdcSrc, ref NativePoint pptSrc, int crKey, ref BlendFunction pblend, int dwFlags);
            [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
            [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
            [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
            [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
            [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hobject);
            [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hobject);

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams createParams = base.CreateParams;
                    createParams.ExStyle |= WsExLayered;
                    return createParams;
                }
            }

            /// <summary>Shows the bitmap (non-premultiplied ARGB) as the whole window, at the given screen position.</summary>
            public void Present(Bitmap bitmap, Point location)
            {
                if (!IsHandleCreated || bitmap == null)
                    return;
                IntPtr screenDc = GetDC(IntPtr.Zero);
                IntPtr memoryDc = CreateCompatibleDC(screenDc);
                IntPtr bitmapHandle = IntPtr.Zero;
                IntPtr oldObject = IntPtr.Zero;
                try
                {
                    bitmapHandle = bitmap.GetHbitmap(Color.FromArgb(0));
                    oldObject = SelectObject(memoryDc, bitmapHandle);
                    NativePoint destination = new NativePoint { X = location.X, Y = location.Y };
                    NativeSize size = new NativeSize { Cx = bitmap.Width, Cy = bitmap.Height };
                    NativePoint source = new NativePoint();
                    BlendFunction blend = new BlendFunction { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
                    UpdateLayeredWindow(Handle, screenDc, ref destination, ref size, memoryDc, ref source, 0, ref blend, UlwAlpha);
                }
                finally
                {
                    if (oldObject != IntPtr.Zero)
                        SelectObject(memoryDc, oldObject);
                    if (bitmapHandle != IntPtr.Zero)
                        DeleteObject(bitmapHandle);
                    DeleteDC(memoryDc);
                    ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }

        /// <summary>
        /// Renders the whole pop-up (picture, and for the neumorphic styles the raised border, shadows and
        /// inside shadow) into one bitmap. Helpers work in logical units, so the graphics are scaled by _scale.
        /// </summary>
        private Bitmap RenderArtworkPopup(Image artwork, int pictureWidth, int pictureHeight, int margin)
        {
            Bitmap bitmap = new Bitmap(pictureWidth + margin * 2, pictureHeight + margin * 2,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            int style = _settings.ArtworkPopupStyle;
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.ScaleTransform(_scale, _scale);
                RectangleF picture = new RectangleF(margin / _scale, margin / _scale,
                    pictureWidth / _scale, pictureHeight / _scale);
                float radius = Math.Min(_settings.ArtworkPopupCorner,
                    Math.Min(pictureWidth, pictureHeight) / 2f) / _scale;
                g.Clear(Color.Transparent);
                if (style != 0)
                    DrawRaisedGradientBorder(g, picture, radius, _settings.ArtworkPopupBorderWidth,
                        _settings.ArtworkPopupNeumorphDistance, _settings.ArtworkPopupBorderTopArgb,
                        _settings.ArtworkPopupBorderBottomArgb, _settings.ArtworkPopupBorderMiddleEnabled,
                        _settings.ArtworkPopupBorderMiddleArgb);
                GraphicsState state = g.Save();
                using (GraphicsPath shape = RoundedRectangle(picture, radius))
                {
                    if (radius > 0f)
                        g.SetClip(shape, CombineMode.Intersect);
                    // mirrored edge wrap: no blurred halo on the picture's outermost pixels
                    using (System.Drawing.Imaging.ImageAttributes wrap = new System.Drawing.Imaging.ImageAttributes())
                    {
                        wrap.SetWrapMode(WrapMode.TileFlipXY);
                        g.DrawImage(artwork,
                            new[] { new PointF(picture.Left, picture.Top), new PointF(picture.Right, picture.Top),
                                new PointF(picture.Left, picture.Bottom) },
                            new RectangleF(0f, 0f, artwork.Width, artwork.Height), GraphicsUnit.Pixel, wrap);
                    }
                }
                g.Restore(state);
                if (style == 2)
                    DrawInnerShadow(g, picture, radius, _settings.ArtworkPopupInsideWidth,
                        _settings.ArtworkPopupInsideStrength);
            }
            return bitmap;
        }

        private void ShowLargeArtwork()
        {
            Image artwork = LoadArtwork() ?? _embeddedArtwork;
            if (artwork == null)
            {
                TraceArtworkError("show large artwork",
                    new InvalidOperationException("No artwork is available for the current track."));
                return;
            }
            if (_artworkPopup != null && !_artworkPopup.IsDisposed)
            {
                // the button toggles: a second click closes the pop-up
                _artworkPopup.Close();
                return;
            }
            Bitmap copy = new Bitmap(artwork);
            Rectangle screenArea = Screen.FromControl(this).WorkingArea;
            LayeredPopupForm popup = new LayeredPopupForm
            {
                Text = "Album artwork",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.Black,
                KeyPreview = true,
                ShowInTaskbar = false
            };
            Bitmap rendered = null;
            int size = Math.Max(200, Math.Min(3000, _settings.ArtworkPopupSize));
            Point centre = Point.Empty;
            bool changed = false;

            // (re)builds the bitmap and the window for the current size, keeping the window centre where it is
            Action rebuild = delegate
            {
                float fit = Math.Min((float)size / copy.Width, (float)size / copy.Height);
                int pictureWidth = Math.Max(60, (int)Math.Round(copy.Width * fit));
                int pictureHeight = Math.Max(60, (int)Math.Round(copy.Height * fit));
                int margin = _settings.ArtworkPopupStyle == 0 ? 0
                    : _settings.ArtworkPopupBorderWidth + _settings.ArtworkPopupNeumorphDistance + 4;
                Bitmap next = RenderArtworkPopup(copy, pictureWidth, pictureHeight, margin);
                Size windowSize = next.Size;
                Point location = new Point(centre.X - windowSize.Width / 2, centre.Y - windowSize.Height / 2);
                popup.Bounds = new Rectangle(location, windowSize);
                Bitmap previous = rendered;
                rendered = next;
                popup.Present(rendered, location);
                if (previous != null)
                    previous.Dispose();
            };

            // initial position: centre of the screen plus the configured offset
            centre = new Point(screenArea.Left + screenArea.Width / 2 + _settings.ArtworkPopupOffsetX,
                screenArea.Top + screenArea.Height / 2 + _settings.ArtworkPopupOffsetY);
            rebuild();

            popup.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape)
                    popup.Close();
            };

            // mouse wheel = size; hold the button and drag = move; a click without dragging closes
            MouseEventHandler wheel = delegate(object sender, MouseEventArgs e)
            {
                if (e.Delta == 0)
                    return;
                int notches = Math.Max(1, Math.Abs(e.Delta) / 120);
                float factor = (float)Math.Pow(e.Delta > 0 ? 1.05 : 1 / 1.05, notches);
                int next = Math.Max(200, Math.Min(3000, (int)Math.Round(size * factor)));
                if (next == size)
                    next = Math.Max(200, Math.Min(3000, size + (e.Delta > 0 ? 10 : -10)));
                if (next == size)
                    return;
                size = next;
                changed = true;
                rebuild();
            };
            popup.MouseWheel += wheel;
            Point pressScreen = Point.Empty;
            Point pressCentre = Point.Empty;
            bool pressed = false;
            bool dragging = false;
            popup.MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left)
                    return;
                pressed = true;
                dragging = false;
                pressScreen = Cursor.Position;
                pressCentre = centre;
            };
            popup.MouseMove += delegate(object sender, MouseEventArgs e)
            {
                if (!pressed)
                    return;
                Point now = Cursor.Position;
                int dx = now.X - pressScreen.X;
                int dy = now.Y - pressScreen.Y;
                if (!dragging && Math.Abs(dx) < 4 && Math.Abs(dy) < 4)
                    return;
                dragging = true;
                centre = new Point(pressCentre.X + dx, pressCentre.Y + dy);
                popup.Location = new Point(centre.X - popup.Width / 2, centre.Y - popup.Height / 2);
                popup.Present(rendered, popup.Location);
            };
            popup.MouseUp += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left || !pressed)
                    return;
                pressed = false;
                if (dragging)
                {
                    dragging = false;
                    changed = true;
                    return;
                }
                popup.Close();
            };

            _artworkPopup = popup;
            popup.FormClosed += delegate
            {
                if (changed && ArtworkPopupChanged != null)
                {
                    // store the position as an offset from the screen centre, like the settings sliders
                    ArtworkPopupChanged(size, centre.X - (screenArea.Left + screenArea.Width / 2),
                        centre.Y - (screenArea.Top + screenArea.Height / 2));
                }
                _artworkPopup = null;
                if (rendered != null)
                    rendered.Dispose();
                copy.Dispose();
                popup.Dispose();
            };
            Form owner = FindForm();
            if (owner == null)
                popup.Show();
            else
                popup.Show(owner);
            popup.Present(rendered, popup.Location);
            popup.Activate();
        }

        private void SetRatingFromPoint(PointF point)
        {
            if (_playerRatingBounds.Width <= 0f || point.X < _playerRatingBounds.Left)
                return;
            float position = (point.X - _playerRatingBounds.Left) /
                _playerRatingBounds.Width * 5f;
            int starIndex = Math.Max(0, Math.Min(4, (int)position));
            float positionWithinStar = position - starIndex;
            float rating = starIndex + (positionWithinStar < 0.5f ? 0.5f : 1f);
            string url = _api.NowPlaying_GetFileUrl != null ? _api.NowPlaying_GetFileUrl() : null;
            if (string.IsNullOrEmpty(url) || _api.Library_SetFileTag == null ||
                _api.Library_CommitTagsToFile == null)
            {
                TraceArtworkError("set rating",
                    new InvalidOperationException("MusicBee's rating-tag APIs are unavailable."));
                return;
            }
            try
            {
                string value = ((int)(rating * 20f)).ToString(CultureInfo.InvariantCulture);
                if (!_api.Library_SetFileTag(url, Plugin.MetaDataType.Rating, value))
                    throw new InvalidOperationException("MusicBee rejected the rating tag.");
                if (!_api.Library_CommitTagsToFile(url))
                    throw new InvalidOperationException("MusicBee could not commit the rating tag.");
                _ratingStars = rating;
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("set rating", ex); }
        }

        private void ToggleMute()
        {
            if (_api.Player_SetMute == null)
            {
                if (!_muteApiUnavailableLogged)
                {
                    _muteApiUnavailableLogged = true;
                    TraceArtworkError("toggle mute",
                        new InvalidOperationException("MusicBee's mute control API is unavailable."));
                }
                return;
            }

            try
            {
                bool currentMute = _api.Player_GetMute != null ? _api.Player_GetMute() : _muted;
                bool requestedMute = !currentMute;
                if (!_api.Player_SetMute(requestedMute))
                {
                    TraceArtworkError("toggle mute",
                        new InvalidOperationException("MusicBee rejected the mute command."));
                    return;
                }
                _muted = requestedMute;
                _muteApiUnavailableLogged = false;
                Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("toggle mute", ex);
            }
        }

        private void HandleMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                SettingsRequested?.Invoke();
                return;
            }
            if (_scale <= 0f)
                return;
            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            if (_settings.ShowPlayerControls)
            {
                for (int i = 0; i < _playerControlBounds.Length; i++)
                {
                    if (!_playerControlBounds[i].Contains(point))
                        continue;
                    if (i == 34)
                    {
                        CycleOutputEqualiser(point, 1);
                        return;
                    }
                    if (i == 35)
                    {
                        ActivateLoudnessCell(FindLoudnessCell(point));
                        return;
                    }
                    InvokePlayerControl(i);
                    return;
                }
                if (_settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point))
                    return;
                if (_showRating && _playerRatingBounds.Contains(point))
                {
                    SetRatingFromPoint(point);
                    return;
                }
                if (_settings.ShowPlaybackProgress && _progressBarBounds.Contains(point))
                {
                    SeekFromPoint(point);
                    return;
                }
                if (_settings.ShowPlaybackProgress && _durationTimeBounds.Contains(point))
                {
                    _showRemainingTime = !_showRemainingTime;
                    _settings.ShowRemainingTime = _showRemainingTime;
                    TimeDisplayModeChanged?.Invoke(_showRemainingTime);
                    Invalidate();
                    return;
                }
            }
        }

        private void HandleMouseMove(object sender, MouseEventArgs e)
        {
            if (_scale <= 0f)
                return;
            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            if (_draggingVolume)
            {
                SetVolumeFromPoint(point);
                Cursor = Cursors.Hand;
                return;
            }
            bool overTransport = false;
            int hoveredControl = -1;
            int previousLoudnessCell = _hoveredLoudnessCell;
            if (_settings.ShowPlayerControls)
            {
                for (int i = 0; i < _playerControlBounds.Length; i++)
                {
                    if (!_playerControlBounds[i].Contains(point))
                        continue;
                    hoveredControl = i;
                    break;
                }
                if (_playerControlBounds[35].Contains(point))
                    _hoveredLoudnessCell = FindLoudnessCell(point);
                else
                    _hoveredLoudnessCell = -1;
                overTransport = hoveredControl >= 0;
                overTransport |= _settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point);
                overTransport |= _showRating && _playerRatingBounds.Contains(point);
                overTransport |= _settings.ShowPlaybackProgress &&
                    (_progressBarBounds.Contains(point) || _durationTimeBounds.Contains(point));
            }
            else
                _hoveredLoudnessCell = -1;
            if (previousLoudnessCell != _hoveredLoudnessCell)
                Invalidate();
            if (_hoveredPlayerControl != hoveredControl)
            {
                _hoveredPlayerControl = hoveredControl;
                _buttonToolTip.SetToolTip(this, hoveredControl >= 0 ? (PlayerButtonToolTipText(hoveredControl) ?? string.Empty) : string.Empty);
                if (_settings.ShowPlayerControls)
                    Invalidate();
            }
            Cursor = overTransport ? Cursors.Hand : Cursors.Default;
        }

        private void SeekFromPoint(PointF point)
        {
            if (_progressBarBounds.Width <= 0f || _api.Player_SetPosition == null)
                return;
            try
            {
                int duration = _api.NowPlaying_GetDuration != null ? _api.NowPlaying_GetDuration() : 0;
                if (duration <= 0)
                    return;
                float fraction = Math.Max(0f, Math.Min(1f,
                    (point.X - _progressBarBounds.Left) / _progressBarBounds.Width));
                if (!_api.Player_SetPosition((int)Math.Round(duration * fraction)))
                    throw new InvalidOperationException("MusicBee rejected the seek request.");
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("seek from progress bar", ex); }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (_settings.ShowPlayerControls && _scale > 0f && e.Delta != 0)
            {
                PointF point = new PointF(e.X / _scale, e.Y / _scale);
                if (_playerControlBounds[34].Contains(point))
                {
                    CycleOutputEqualiser(point, e.Delta > 0 ? 1 : -1);
                    return;
                }
                if (_playerControlBounds[35].Contains(point))
                {
                    try { LoudnessCycle?.Invoke(e.Delta > 0 ? 1 : -1); }
                    catch (Exception ex) { TraceArtworkError("cycle loudness mode", ex); }
                    Invalidate();
                    return;
                }
            }
            base.OnMouseWheel(e);
        }

        private int FindLoudnessCell(PointF point)
        {
            for (int i = 0; i < _loudnessCellBounds.Length; i++)
                if (_loudnessCellBounds[i].Contains(point))
                    return i;
            return -1;
        }

        private void ActivateLoudnessCell(int cell)
        {
            try
            {
                if (cell == 0)
                    LoudnessToggle?.Invoke();
                else if (cell > 0 && LoudnessSelectMode != null)
                    LoudnessSelectMode(cell + 1);
            }
            catch (Exception ex) { TraceArtworkError("select loudness mode", ex); }
            Invalidate();
        }

        private void CycleOutputEqualiser(PointF point, int direction)
        {
            try
            {
                float splitX = (_outputEqSideBounds[0].Right + _outputEqSideBounds[1].Left) / 2f;
                Action<int> cycle = point.X < splitX
                    ? OutputDeviceCycle : EqualiserCycle;
                cycle?.Invoke(direction);
            }
            catch (Exception ex) { TraceArtworkError("cycle output/equaliser control", ex); }
            Invalidate();
        }

        private static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0f)
            {
                path.AddRectangle(bounds);
                return path;
            }
            RectangleF arc = new RectangleF(bounds.X, bounds.Y, diameter, diameter);
            path.AddArc(arc, 180f, 90f);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270f, 90f);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0f, 90f);
            arc.X = bounds.X;
            path.AddArc(arc, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        private static PointF[] StarPoints(float centerX, float centerY, float outerRadius, float innerRadius)
        {
            PointF[] points = new PointF[10];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = -Math.PI / 2d + i * Math.PI / 5d;
                float radius = i % 2 == 0 ? outerRadius : innerRadius;
                points[i] = new PointF(centerX + (float)Math.Cos(angle) * radius,
                    centerY + (float)Math.Sin(angle) * radius);
            }
            return points;
        }
    }
}

namespace MusicBeePlugin
{
    // ===== Plugin.cs ===================================================
    // Borderless window that can still be resized by dragging its edges and corners, with a thin outline.
    internal sealed class ResizableForm : Form
    {
        private const int WM_NCHITTEST = 0x84;

        public ResizableForm()
        {
            DoubleBuffered = true;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                if ((int)m.Result == 1)   // HTCLIENT: the pointer is over the form's own border area
                {
                    long v = m.LParam.ToInt64();
                    Point p = PointToClient(new Point((short)(v & 0xFFFF), (short)((v >> 16) & 0xFFFF)));
                    int g = Ui.S(7);
                    bool l = p.X < g, r = p.X >= Width - g, t = p.Y < g, b = p.Y >= Height - g;
                    if (t && l) m.Result = (IntPtr)13;        // HTTOPLEFT
                    else if (t && r) m.Result = (IntPtr)14;   // HTTOPRIGHT
                    else if (b && l) m.Result = (IntPtr)16;   // HTBOTTOMLEFT
                    else if (b && r) m.Result = (IntPtr)17;   // HTBOTTOMRIGHT
                    else if (l) m.Result = (IntPtr)10;        // HTLEFT
                    else if (r) m.Result = (IntPtr)11;        // HTRIGHT
                    else if (t) m.Result = (IntPtr)12;        // HTTOP
                    else if (b) m.Result = (IntPtr)15;        // HTBOTTOM
                }
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Color.FromArgb(190, 190, 196)))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }

    // Lets the toolbar boxes ask the plugin to open the settings window (right-click). Safe to call from any thread.
    internal static class SettingsWindow
    {
        public static Action Request;
    }

    // One MusicBee plugin that hosts three toolbar tools:
    //   - Equaliser Panel (preset name box, cycles linked .sde presets)
    //   - Loudness (OFF / ON / Omega / Bass / Mid / Tre preset pairing)
    //   - Output Device (shows / cycles the audio output device)
    // Each tool lives in its own class and keeps its settings in one shared file (see SettingsStore).
    // The settings are one set of tabs, shown both in MusicBee's Preferences > Plugins and in a stand-alone
    // window that opens when you right-click any of the boxes.
    // Build: PlayerBarInMainPlayer.csproj; this file contains the integrated MusicBee API interface and tool modules.
    public partial class Plugin
    {
        private MusicBeeApiInterface mbApiInterface;
        private IntPtr musicBeeMainWindow;
        private Form settingsForm;
        private string storageDir;

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr windowHandle, int message, IntPtr wParam, IntPtr lParam);

        private readonly EqualiserPanelModule equaliser = new EqualiserPanelModule();
        private readonly LoudnessModule loudness = new LoudnessModule();
        private readonly OutputDeviceModule outputDevice = new OutputDeviceModule();

        private void InitialiseToolbarTools(IntPtr apiInterfacePtr)
        {
            mbApiInterface = new MusicBeeApiInterface();
            mbApiInterface.Initialise(apiInterfacePtr);
            try { musicBeeMainWindow = mbApiInterface.MB_GetWindowHandle(); } catch { }
            string legacyStorageDir = null;
            try { legacyStorageDir = mbApiInterface.Setting_GetPersistentStoragePath(); } catch { }
            MigrateToolbarFilesToPluginDirectory();
            MigrateLegacyToolbarSettingsFiles(legacyStorageDir);
            storageDir = _settingsDirectory;
            SettingsStore.Configure(storageDir, legacyStorageDir);

            BarHub.Refresh = RefreshIntegratedToolbarPanels;
            SettingsWindow.Request = RequestSettingsWindow;
            BarSettings.Dir = storageDir;
            BarSettings.Load();

            // A failure in one tool must not stop the others from loading.
            try { equaliser.Init(mbApiInterface); } catch (Exception ex) { Trace("Equaliser failed to start: " + ex); }
            try { loudness.Init(mbApiInterface); } catch (Exception ex) { Trace("Loudness failed to start: " + ex); }
            try { outputDevice.Init(mbApiInterface); } catch (Exception ex) { Trace("Output Device failed to start: " + ex); }
        }

        private void MigrateToolbarFilesToPluginDirectory()
        {
            string oldDirectory = Path.Combine(_settingsDirectory, "ToolbarTools");
            if (!Directory.Exists(oldDirectory))
                return;

            string root = Path.GetFullPath(_settingsDirectory).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;
            string[] oldFiles;
            try { oldFiles = Directory.GetFiles(oldDirectory, "*", SearchOption.AllDirectories); }
            catch (Exception ex)
            {
                PluginLog.Error("list former ToolbarTools files", ex);
                return;
            }
            foreach (string source in oldFiles)
            {
                string relativePath = source.Substring(Path.GetFullPath(oldDirectory).TrimEnd(
                    Path.DirectorySeparatorChar).Length + 1);
                string destination = Path.Combine(root, relativePath);
                try
                {
                    if (File.Exists(destination))
                        continue;
                    string destinationDirectory = Path.GetDirectoryName(destination);
                    if (!string.IsNullOrEmpty(destinationDirectory))
                        Directory.CreateDirectory(destinationDirectory);
                    File.Move(source, destination);
                }
                catch (Exception ex)
                {
                    PluginLog.Error("migrate toolbar settings file " + relativePath, ex);
                }
            }
        }

        private void MigrateLegacyToolbarSettingsFiles(string legacyDirectory)
        {
            if (string.IsNullOrWhiteSpace(legacyDirectory) || !Directory.Exists(legacyDirectory))
                return;
            if (string.Equals(Path.GetFullPath(legacyDirectory).TrimEnd(Path.DirectorySeparatorChar),
                Path.GetFullPath(_settingsDirectory).TrimEnd(Path.DirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase))
                return;

            string[] prefixes = { "Bar.", "EqualiserPanel.", "Loudness.", "OutputDevice." };
            string[] oldFiles;
            try { oldFiles = Directory.GetFiles(legacyDirectory); }
            catch (Exception ex)
            {
                PluginLog.Error("list legacy toolbar settings", ex);
                return;
            }
            foreach (string source in oldFiles)
            {
                string name = Path.GetFileName(source);
                bool isToolbarLog = name == "Loudness.log" || name == "Loudness-error.log";
                bool isToolbarSetting = !isToolbarLog && (name == "EQ-Output-Loundess.settings" ||
                    name == "Settings.window" ||
                    prefixes.Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));
                if (!isToolbarSetting)
                    continue;

                string destination = Path.Combine(_settingsDirectory, name);
                try
                {
                    if (!File.Exists(destination))
                        File.Move(source, destination);
                }
                catch (Exception ex)
                {
                    PluginLog.Error("migrate legacy toolbar setting " + name, ex);
                }
            }
        }

        // MusicBee's Configure button (Preferences > Plugins): opens the settings window.
        public bool Configure(IntPtr panelHandle)
        {
            try
            {
                RequestSettingsWindow();
                return true;
            }
            catch (Exception ex)
            {
                Trace("Configure failed: " + ex);
                return false;
            }
        }

        // The two tabs of the settings window.
        private void BuildTabs(Control host)
        {
            foreach (Control old in host.Controls) old.Dispose();
            host.Controls.Clear();

            host.SuspendLayout();
            var tabs = new FlatTabs();
            host.Controls.Add(tabs);

            AddTab(tabs, "Pairing & Devices", true, stack =>
            {
                outputDevice.BuildSetupCards(stack);
                equaliser.BuildSetupCards(stack);
                loudness.BuildSetupCards(stack);
            });
            host.ResumeLayout(true);
        }

        // deferred = built right after the window has appeared, so opening the window is quick
        private void AddTab(TabControl tabs, string title, bool deferred, Action<Control> build)
        {
            var page = new TabPage(title) { UseVisualStyleBackColor = false, BackColor = Ui.PageBack };
            tabs.TabPages.Add(page);
            Action fill = () =>
            {
                if (page.IsDisposed) return;
                page.SuspendLayout();
                try { build(Ui.CreatePage(page)); }
                catch (Exception ex) { Trace(title + " settings failed: " + ex.Message); }
                finally { page.ResumeLayout(true); }
                Ui.Smooth(page);
            };
            if (!deferred) { fill(); return; }

            Action post = () =>
            {
                try { tabs.BeginInvoke(fill); } catch { }
            };
            if (tabs.IsHandleCreated) post();
            else tabs.HandleCreated += (s, e) => post();
        }

        // ---- integrated player-bar controls -------------------------------------------------------------

        // Re-reads all settings in every tool (after Reset or Load).
        private void ReloadAll()
        {
            try { BarSettings.Load(); BarHub.Refresh?.Invoke(); } catch (Exception ex) { Trace("Toolbar box reload: " + ex.Message); }
            try { equaliser.ReloadSettings(); } catch (Exception ex) { Trace("Equaliser reload: " + ex.Message); }
            try { loudness.ReloadSettings(); } catch (Exception ex) { Trace("Loudness reload: " + ex.Message); }
            try { outputDevice.ReloadSettings(); } catch (Exception ex) { Trace("Output Device reload: " + ex.Message); }
        }

        // ---- right-click settings window -----------------------------------------------------------------

        // Called from a toolbar box's own thread: hop to MusicBee's UI thread, where the settings controls are built.
        private void RequestSettingsWindow()
        {
            Control main = null;
            try { if (musicBeeMainWindow != IntPtr.Zero) main = Control.FromHandle(musicBeeMainWindow); } catch { }

            if (main != null && !main.IsDisposed && main.IsHandleCreated)
            {
                try { main.BeginInvoke((Action)ShowSettingsWindow); return; }
                catch (Exception ex) { Trace("Dispatch to MusicBee's UI thread failed: " + ex.Message); }
            }
            ShowSettingsWindow();
        }

        private const string WindowBoundsFileName = "Settings.window";

        // x,y,width,height of the settings window, only if it still lands on a screen.
        private bool TryLoadWindowBounds(out Rectangle bounds)
        {
            bounds = Rectangle.Empty;
            try
            {
                string[] v = SettingsStore.ReadAllText(System.IO.Path.Combine(storageDir, WindowBoundsFileName)).Trim().Split(',');
                int x, y, w, h;
                if (v.Length != 4 ||
                    !int.TryParse(v[0], out x) || !int.TryParse(v[1], out y) ||
                    !int.TryParse(v[2], out w) || !int.TryParse(v[3], out h) ||
                    w < Ui.S(620) || h < Ui.S(420)) return false;

                var r = new Rectangle(x, y, w, h);
                foreach (Screen screen in Screen.AllScreens)
                {
                    Rectangle overlap = Rectangle.Intersect(screen.WorkingArea, r);
                    if (overlap.Width >= Ui.S(120) && overlap.Height >= Ui.S(60) && screen.WorkingArea.Contains(r.X + 40, r.Y + 10))
                    {
                        bounds = r;
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        private void SaveWindowBounds(Form form)
        {
            try
            {
                if (form == null || form.WindowState != FormWindowState.Normal) return;
                Rectangle b = form.Bounds;
                SettingsStore.WriteAllText(System.IO.Path.Combine(storageDir, WindowBoundsFileName),
                    b.X + "," + b.Y + "," + b.Width + "," + b.Height);
            }
            catch { }
        }

        private void ShowSettingsWindow()
        {
            try
            {
                if (settingsForm != null && !settingsForm.IsDisposed)
                {
                    if (settingsForm.WindowState == FormWindowState.Minimized) settingsForm.WindowState = FormWindowState.Normal;
                    settingsForm.Show();
                    settingsForm.Activate();
                    return;
                }

                Control main = null;
                try { if (musicBeeMainWindow != IntPtr.Zero) main = Control.FromHandle(musicBeeMainWindow); } catch { }

                var form = new ResizableForm
                {
                    Text = "Toolbar Tools Settings",
                    FormBorderStyle = FormBorderStyle.None,
                    StartPosition = FormStartPosition.CenterScreen,
                    AutoScaleMode = AutoScaleMode.None,
                    ClientSize = new Size(Ui.S(660), Ui.S(600)),
                    MinimumSize = new Size(Ui.S(620), Ui.S(420)),
                    BackColor = Ui.WindowBack,
                    Padding = new Padding(Ui.S(7)),   // the edge strip used for resizing
                    ShowInTaskbar = false,
                    KeyPreview = true,
                    Font = Ui.Normal
                };

                // remembered position and size
                Rectangle savedBounds;
                if (TryLoadWindowBounds(out savedBounds))
                {
                    form.StartPosition = FormStartPosition.Manual;
                    form.Bounds = savedBounds;
                }
                form.ResizeEnd += (s, e) => SaveWindowBounds(form);
                var root = new Panel { Dock = DockStyle.Fill, BackColor = Ui.WindowBack };
                form.Controls.Add(root);

                // body (the tabs) first, then bottom and top bars, so docking leaves it the middle
                var body = new Panel { Dock = DockStyle.Fill, BackColor = Ui.WindowBack, Padding = new Padding(Ui.S(10), 0, Ui.S(10), 0) };
                root.Controls.Add(body);

                // ---- bottom bar: Reset | Save | Load ......... Close
                var bottom = new Panel { Dock = DockStyle.Bottom, Height = Ui.S(66), BackColor = Ui.WindowBack };
                root.Controls.Add(bottom);
                Button reset = Ui.MakeButton("Reset Everything To Default");
                Button save = Ui.MakeButton("Save Settings...");
                Button load = Ui.MakeButton("Load Settings...");
                Button close = Ui.MakeButton("Close", true);
                reset.MinimumSize = new Size(Ui.S(200), Ui.S(38));
                save.MinimumSize = new Size(Ui.S(130), Ui.S(38));
                load.MinimumSize = new Size(Ui.S(130), Ui.S(38));
                close.MinimumSize = new Size(Ui.S(90), Ui.S(38));
                var left = new FlowLayoutPanel
                {
                    Dock = DockStyle.Left, AutoSize = true, WrapContents = false, BackColor = Ui.WindowBack,
                    Padding = new Padding(Ui.S(7), Ui.S(12), 0, 0)
                };
                left.Controls.Add(reset);
                left.Controls.Add(save);
                left.Controls.Add(load);
                var right = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right, AutoSize = true, WrapContents = false, BackColor = Ui.WindowBack,
                    Padding = new Padding(0, Ui.S(12), Ui.S(7), 0)
                };
                right.Controls.Add(close);
                bottom.Controls.Add(left);
                bottom.Controls.Add(right);

                // ---- top bar: title and the x button (drag the bar to move the window)
                var top = new Panel { Dock = DockStyle.Top, Height = Ui.S(50), BackColor = Ui.WindowBack };
                root.Controls.Add(top);
                var title = new Label
                {
                    Text = "Toolbar Tools Settings", Font = Ui.Title, ForeColor = Ui.TextColour, BackColor = Ui.WindowBack,
                    AutoSize = true, Location = new Point(Ui.S(14), Ui.S(10))
                };
                var x = new Button
                {
                    Text = "\u2715", Font = Ui.Normal, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                    BackColor = Color.FromArgb(236, 236, 240), ForeColor = Ui.TextColour, Cursor = Cursors.Hand,
                    Size = new Size(Ui.S(34), Ui.S(34))
                };
                x.FlatAppearance.BorderSize = 0;
                Action placeX = () => x.Location = new Point(top.Width - x.Width - Ui.S(8), (top.Height - x.Height) / 2);
                top.Resize += (s, e) => placeX();
                placeX();
                top.Controls.Add(title);
                top.Controls.Add(x);
                MouseEventHandler drag = (s, e) =>
                {
                    if (e.Button != MouseButtons.Left) return;
                    ReleaseCapture();
                    SendMessage(form.Handle, 0xA1, (IntPtr)2, IntPtr.Zero);   // WM_NCLBUTTONDOWN, HTCAPTION
                };
                top.MouseDown += drag;
                title.MouseDown += drag;

                BuildTabs(body);

                x.Click += (s, e) => form.Close();
                close.Click += (s, e) => form.Close();
                form.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) form.Close(); };

                reset.Click += (s, e) =>
                {
                    if (MessageBox.Show(form, "Reset the settings of the Equaliser, Loudness and Output Device tools to their defaults?",
                        "Toolbar Tools", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    try
                    {
                        SettingsStore.Clear(storageDir);
                        ReloadAll();
                        BuildTabs(body);
                    }
                    catch (Exception ex) { Trace("Reset failed: " + ex.Message); }
                };

                save.Click += (s, e) =>
                {
                    using (var dialog = new SaveFileDialog())
                    {
                        dialog.Title = "Save settings";
                        dialog.Filter = "Settings (*.settings)|*.settings|All files (*.*)|*.*";
                        dialog.FileName = "EQ-Output-Loundess.settings";
                        if (dialog.ShowDialog(form) != DialogResult.OK) return;
                        try
                        {
                            SaveToolbarToolsSettings();
                            SettingsStore.ExportTo(storageDir, dialog.FileName);
                        }
                        catch (Exception ex) { MessageBox.Show(form, "Could not save the settings:\n" + ex.Message, "Toolbar Tools"); }
                    }
                };

                load.Click += (s, e) =>
                {
                    using (var dialog = new OpenFileDialog())
                    {
                        dialog.Title = "Load settings";
                        dialog.Filter = "Settings (*.settings)|*.settings|All files (*.*)|*.*";
                        if (dialog.ShowDialog(form) != DialogResult.OK) return;
                        try
                        {
                            SettingsStore.ImportFrom(storageDir, dialog.FileName);
                            ReloadAll();
                            BuildTabs(body);
                        }
                        catch (Exception ex) { MessageBox.Show(form, "Could not load the settings:\n" + ex.Message, "Toolbar Tools"); }
                    }
                };

                form.FormClosed += (s, e) =>
                {
                    SaveWindowBounds(form);
                    try { SaveToolbarToolsSettings(); } catch { }
                    settingsForm = null;
                };
                settingsForm = form;
                if (main != null && !main.IsDisposed) form.Show(main);
                else form.Show();
            }
            catch (Exception ex) { Trace("Settings window failed: " + ex); }
        }

        // ---- plugin entry points -------------------------------------------------------------------------

        private void SaveToolbarToolsSettings()
        {
            try { equaliser.SaveSettings(); } catch (Exception ex) { Trace("Equaliser SaveSettings: " + ex.Message); }
            try { loudness.SaveSettings(); } catch (Exception ex) { Trace("Loudness SaveSettings: " + ex.Message); }
            try { outputDevice.SaveSettings(); } catch (Exception ex) { Trace("Output Device SaveSettings: " + ex.Message); }
        }

        private void CloseToolbarTools(PluginCloseReason reason)
        {
            SettingsWindow.Request = null;
            BarHub.Refresh = null;
            try { if (settingsForm != null && !settingsForm.IsDisposed) settingsForm.Close(); } catch { }
            try { SaveToolbarToolsSettings(); } catch (Exception ex) { Trace("Save settings during close: " + ex.Message); }
            try { equaliser.Close(reason); } catch { }
            try { outputDevice.Close(reason); } catch { }
            try { loudness.Close(reason); } catch { }   // last: restores the preset the user started from
        }

        public void Uninstall()
        {
            try { equaliser.Uninstall(); } catch { }
            try { loudness.Uninstall(); } catch { }
            try { outputDevice.Uninstall(); } catch { }
        }

        private void ReceiveToolbarNotification(string sourceFileUrl, NotificationType type)
        {
            try { equaliser.ReceiveNotification(sourceFileUrl, type); } catch (Exception ex) { Trace("Equaliser notification: " + ex.Message); }
            try { loudness.ReceiveNotification(sourceFileUrl, type); } catch (Exception ex) { Trace("Loudness notification: " + ex.Message); }
            try { outputDevice.ReceiveNotification(sourceFileUrl, type); } catch (Exception ex) { Trace("Output Device notification: " + ex.Message); }
        }

        private void Trace(string message)
        {
            PluginLog.Message("Toolbar Tools: " + message);
        }
    }

    // ===== SettingsStore.cs ============================================
    // All three tools keep their settings in ONE file: EQ-Output-Loundess.settings in PlayerBarInMainPlayer.
    // Format: one "name=value" line per setting, where name is the old per-setting file name (e.g. "Loudness.pairs",
    // "OutputDevice.CaptionBar.position") and the value has \ , line feeds and carriage returns escaped.
    //
    // The methods mirror System.IO.File, taking the old per-setting file path, so the tools' code barely changed.
    // Migration: the old combined store and per-setting files are read from their previous locations if needed.
    // New writes go to the plugin data directory; files are only moved from the former ToolbarTools subfolder
    // when the destination does not already exist.
    internal static class SettingsStore
    {
        private const string StoreFileName = "EQ-Output-Loundess.settings";
        private const string NoLegacyKey = "__nolegacy";   // set after a reset / import: old per-setting files are ignored
        private static readonly object sync = new object();
        private static string loadedFrom;
        private static Dictionary<string, string> values;
        private static string storageRoot;
        private static string legacyToolbarRoot;
        private static string legacyStorageRoot;
        private static string legacyCombinedStorePath;

        public static void Configure(string root, string legacyRoot)
        {
            if (string.IsNullOrWhiteSpace(root))
                throw new ArgumentException("Toolbar settings directory is required.", "root");
            lock (sync)
            {
                storageRoot = root;
                legacyToolbarRoot = Path.Combine(storageRoot, "ToolbarTools");
                legacyStorageRoot = legacyRoot;
                Directory.CreateDirectory(storageRoot);
                loadedFrom = null;
                values = null;
                legacyCombinedStorePath = null;
                string destination = Path.Combine(storageRoot, StoreFileName);
                string[] sourcePaths =
                {
                    Path.Combine(legacyToolbarRoot, StoreFileName),
                    string.IsNullOrWhiteSpace(legacyStorageRoot) ? null : Path.Combine(legacyStorageRoot, StoreFileName)
                };
                if (!File.Exists(destination))
                {
                    string source = sourcePaths.FirstOrDefault(path => path != null && File.Exists(path));
                    if (source != null)
                    {
                        try { File.Copy(source, destination); }
                        catch (Exception ex)
                        {
                            legacyCombinedStorePath = source;
                            PluginLog.Error("migrate combined toolbar settings", ex);
                        }
                    }
                }
            }
        }

        private static string StorePath(string settingPath)
        {
            string root = storageRoot;
            return Path.Combine(string.IsNullOrWhiteSpace(root) ? Path.GetDirectoryName(settingPath) : root, StoreFileName);
        }

        private static Dictionary<string, string> Load(string storePath)
        {
            if (values != null && string.Equals(loadedFrom, storePath, StringComparison.OrdinalIgnoreCase)) return values;

            var loaded = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sourcePath = File.Exists(storePath) ? storePath : legacyCombinedStorePath;
            if (!string.IsNullOrWhiteSpace(sourcePath) && File.Exists(sourcePath))
            {
                try
                {
                    foreach (string line in File.ReadAllLines(sourcePath, Encoding.UTF8))
                    {
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        loaded[line.Substring(0, eq)] = Unescape(line.Substring(eq + 1));
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Error("read toolbar settings " + sourcePath, ex);
                    throw;
                }
            }
            values = loaded;
            loadedFrom = storePath;
            return values;
        }

        private static void Save(string storePath)
        {
            var sb = new StringBuilder();
            foreach (var pair in values)
                sb.Append(pair.Key).Append('=').Append(Escape(pair.Value)).Append('\n');

            string temp = storePath + ".tmp";
            File.WriteAllText(temp, sb.ToString(), new UTF8Encoding(false));
            try
            {
                if (File.Exists(storePath)) File.Replace(temp, storePath, null);
                else File.Move(temp, storePath);
            }
            catch
            {
                File.Copy(temp, storePath, true);
                try { File.Delete(temp); } catch { }
            }
        }

        private static string Escape(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        private static string Unescape(string s)
        {
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < s.Length)
                {
                    char n = s[++i];
                    sb.Append(n == 'n' ? '\n' : n == 'r' ? '\r' : n);
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }

        // Forgets every setting (all tools go back to their defaults).
        public static void Clear(string storageDir)
        {
            lock (sync)
            {
                string storePath = Path.Combine(storageDir, StoreFileName);
                values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                loadedFrom = storePath;
                values[NoLegacyKey] = "1";
                Save(storePath);
            }
        }

        public static void ExportTo(string storageDir, string destination)
        {
            lock (sync)
            {
                string storePath = Path.Combine(storageDir, StoreFileName);
                Load(storePath);
                Save(storePath);
                File.Copy(storePath, destination, true);
            }
        }

        public static void ImportFrom(string storageDir, string source)
        {
            lock (sync)
            {
                string storePath = Path.Combine(storageDir, StoreFileName);
                File.Copy(source, storePath, true);
                values = null;
                Load(storePath)[NoLegacyKey] = "1";
                Save(storePath);
            }
        }

        public static bool Exists(string settingPath)
        {
            lock (sync)
            {
                string name = Path.GetFileName(settingPath);
                Dictionary<string, string> d = Load(StorePath(settingPath));
                return d.ContainsKey(name) ||
                    (!d.ContainsKey(NoLegacyKey) && FindLegacySettingPath(settingPath) != null);
            }
        }

        private static string FindLegacySettingPath(string settingPath)
        {
            if (File.Exists(settingPath))
                return settingPath;

            string name = Path.GetFileName(settingPath);
            foreach (string root in new[] { legacyToolbarRoot, legacyStorageRoot })
            {
                if (string.IsNullOrWhiteSpace(root))
                    continue;
                string candidate = Path.Combine(root, name);
                if (File.Exists(candidate))
                    return candidate;
            }
            return null;
        }

        // Throws FileNotFoundException when the setting does not exist, like File.ReadAllText.
        public static string ReadAllText(string settingPath)
        {
            string legacyPath;
            lock (sync)
            {
                string value;
                Dictionary<string, string> d = Load(StorePath(settingPath));
                if (d.TryGetValue(Path.GetFileName(settingPath), out value)) return value;
                if (d.ContainsKey(NoLegacyKey)) throw new FileNotFoundException("Setting not stored", settingPath);
                legacyPath = FindLegacySettingPath(settingPath);
            }
            if (legacyPath == null)
                throw new FileNotFoundException("Setting not stored", settingPath);
            return File.ReadAllText(legacyPath);
        }

        public static void WriteAllText(string settingPath, string text)
        {
            lock (sync)
            {
                string storePath = StorePath(settingPath);
                Load(storePath)[Path.GetFileName(settingPath)] = text ?? "";
                Save(storePath);
            }
        }

        public static string[] ReadAllLines(string settingPath)
        {
            string text = ReadAllText(settingPath);
            var lines = new List<string>(text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'));
            if (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            return lines.ToArray();
        }

        public static string[] ReadAllLines(string settingPath, Encoding encoding)
        {
            return ReadAllLines(settingPath);
        }

        public static void WriteAllLines(string settingPath, IEnumerable<string> lines)
        {
            var sb = new StringBuilder();
            foreach (string line in lines) sb.Append(line).Append('\n');
            WriteAllText(settingPath, sb.ToString());
        }
    }

    // ===== SettingsUi.cs ===============================================
    // Look and building blocks of the settings pages: flat tabs, rounded cards, sliders with a value read-out.
    internal static class Ui
    {
        public static readonly Color WindowBack = Color.FromArgb(244, 244, 246);
        public static readonly Color PageBack = Color.White;
        public static readonly Color CardBack = Color.FromArgb(248, 248, 250);
        public static readonly Color CardBorder = Color.FromArgb(227, 227, 232);
        public static readonly Color TextColour = Color.FromArgb(34, 34, 34);
        public static readonly Color MutedText = Color.FromArgb(120, 120, 120);
        public static readonly Color TabBack = Color.FromArgb(232, 232, 236);
        public static readonly Color DarkButton = Color.FromArgb(51, 51, 51);
        public static readonly Color TrackFill = Color.FromArgb(51, 51, 51);
        public static readonly Color TrackEmpty = Color.FromArgb(221, 221, 221);

        private static float scale;
        public static float Scale
        {
            get
            {
                if (scale <= 0f)
                {
                    scale = 1f;
                    try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) { scale = Math.Max(1f, g.DpiY / 96f); } } catch { }
                }
                return scale;
            }
        }

        public static int S(int value) { return (int)Math.Round(value * Scale); }

        private static Font normal, bold, title, cardTitle;
        public static Font Normal { get { return normal ?? (normal = new Font("Segoe UI", 11f)); } }
        public static Font Bold { get { return bold ?? (bold = new Font("Segoe UI", 11f, FontStyle.Bold)); } }
        public static Font Title { get { return title ?? (title = new Font("Segoe UI", 16f, FontStyle.Bold)); } }
        public static Font CardTitle { get { return cardTitle ?? (cardTitle = new Font("Segoe UI", 12.5f, FontStyle.Bold)); } }

        public static GraphicsPath Rounded(RectangleF b, float radius)
        {
            float d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(b.Left, b.Top, d, d, 180, 90);
            path.AddArc(b.Right - d, b.Top, d, d, 270, 90);
            path.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            path.AddArc(b.Left, b.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Turns on double buffering for every panel / table in 'root' (WinForms leaves it off, which makes big pages repaint slowly).
        public static void Smooth(Control root)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (prop == null) return;
            Action<Control> walk = null;
            walk = c =>
            {
                if (c is TableLayoutPanel || c is FlowLayoutPanel || c is Panel || c is TabPage)
                    try { prop.SetValue(c, true, null); } catch { }
                foreach (Control child in c.Controls) walk(child);
            };
            walk(root);
        }

        // Empties 'host' and puts a scrolling page in it. Returns the stack that cards are added to.
        public static TableLayoutPanel CreatePage(Control host)
        {
            foreach (Control old in host.Controls) old.Dispose();
            host.Controls.Clear();
            host.BackColor = PageBack;

            var scroller = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = PageBack };
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                BackColor = PageBack,
                Padding = new Padding(S(6))
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            scroller.Controls.Add(stack);
            host.Controls.Add(scroller);
            return stack;
        }

        // Puts a second row of tabs in 'host' and returns one scrolling page (a stack for cards) per title.
        public static TableLayoutPanel[] CreateSubPages(Control host, params string[] titles)
        {
            foreach (Control old in host.Controls) old.Dispose();
            host.Controls.Clear();
            host.BackColor = PageBack;

            var tabs = new FlatTabs(true);
            host.Controls.Add(tabs);
            var stacks = new TableLayoutPanel[titles.Length];
            for (int i = 0; i < titles.Length; i++)
            {
                var page = new TabPage(titles[i]) { UseVisualStyleBackColor = false, BackColor = PageBack };
                tabs.TabPages.Add(page);
                stacks[i] = CreatePage(page);
            }
            return stacks;
        }

        // label | a row of check boxes (wraps when the window is narrow)
        public static void AddChecks(Card card, string label, string[] texts, bool[] values, Action<int, bool> onChange)
        {
            var flow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
                BackColor = CardBack, Margin = Padding.Empty
            };
            for (int i = 0; i < texts.Length; i++)
            {
                int index = i;
                var box = new CheckBox
                {
                    Text = texts[i], Checked = values[i], AutoSize = true, Font = Normal, ForeColor = TextColour,
                    BackColor = CardBack, Margin = new Padding(0, S(4), S(16), S(4))
                };
                box.CheckedChanged += (s, e) => { if (onChange != null) onChange(index, box.Checked); };
                flow.Controls.Add(box);
            }
            AddRow(card, label, flow);
        }

        public static Card NewCard(Control stack, string title)
        {
            var card = new Card(title);
            stack.Controls.Add(card);
            return card;
        }

        private static Label MakeLabel(string text, Font font, Color colour)
        {
            return new Label
            {
                Text = text, Font = font, ForeColor = colour, BackColor = CardBack, AutoSize = true,
                Anchor = AnchorStyles.Left, Margin = new Padding(0, S(6), S(8), S(6))
            };
        }

        public static CheckBox AddCheck(Card card, string text, bool value, Action<bool> onChange)
        {
            int row = card.NextRow++;
            var box = new CheckBox
            {
                Text = text, Checked = value, AutoSize = true, Font = Normal, ForeColor = TextColour, BackColor = CardBack,
                Anchor = AnchorStyles.Left, Margin = new Padding(0, S(4), 0, S(4))
            };
            box.CheckedChanged += (s, e) => { if (onChange != null) onChange(box.Checked); };
            card.Rows.Controls.Add(box, 0, row);
            card.Rows.SetColumnSpan(box, 3);
            return box;
        }

        // label | control (stretches over the other two columns)
        public static void AddRow(Card card, string label, Control control)
        {
            int row = card.NextRow++;
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(S(4), S(3), S(4), S(3));
            card.Rows.Controls.Add(MakeLabel(label, Normal, TextColour), 0, row);
            card.Rows.Controls.Add(control, 1, row);
            card.Rows.SetColumnSpan(control, 2);
        }

        // label | number box with a unit (for settings such as a font size)
        public static NumericUpDown AddNumber(Card card, string label, int min, int max, int value, string unit, Action<int> onChange)
        {
            var number = new NumericUpDown
            {
                Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, value)), Font = Normal,
                BorderStyle = BorderStyle.FixedSingle, Width = S(80), Margin = new Padding(0, S(2), S(8), S(2))
            };
            number.ValueChanged += (s, e) => { if (onChange != null) onChange((int)number.Value); };
            var unitLabel = new Label
            {
                Text = unit, Font = Normal, ForeColor = MutedText, BackColor = CardBack, AutoSize = true,
                Anchor = AnchorStyles.Left, Margin = Padding.Empty
            };
            var flow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
                BackColor = CardBack, Margin = Padding.Empty
            };
            flow.Controls.Add(number);
            flow.Controls.Add(unitLabel);
            AddRow(card, label, flow);
            return number;
        }

        // "Icon..." button that picks a PNG, shows the chosen file's name and has a small clear button.
        // The returned panel's Tag is an Action that re-reads getPath (call it after changing the path in code).
        public static FlowLayoutPanel MakeIconPicker(Func<string> getPath, Action<string> setPath)
        {
            var flow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
                BackColor = CardBack, Margin = Padding.Empty
            };
            Button pick = MakeButton("Icon...");
            Button clear = MakeButton("\u2715");
            clear.MinimumSize = new Size(S(34), S(34));
            var tip = new ToolTip();
            flow.Disposed += (s, e) => tip.Dispose();

            Action refresh = () =>
            {
                string path = getPath();
                bool has = !string.IsNullOrEmpty(path);
                string name = has ? Path.GetFileName(path) : "";
                pick.Text = has ? (name.Length > 14 ? name.Substring(0, 12) + "..." : name) : "Icon...";
                clear.Visible = has;
                tip.SetToolTip(pick, has ? path : "Choose a PNG image to use as the icon");
                tip.SetToolTip(clear, "Remove the custom icon");
            };
            refresh();
            flow.Tag = refresh;

            pick.Click += (s, e) =>
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = "Choose an icon";
                    dialog.Filter = "PNG image (*.png)|*.png|Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                    try
                    {
                        string current = getPath();
                        if (!string.IsNullOrEmpty(current)) dialog.InitialDirectory = Path.GetDirectoryName(current);
                    }
                    catch { }
                    if (dialog.ShowDialog(flow.FindForm()) != DialogResult.OK) return;
                    if (IconCache.Get(dialog.FileName) == null)
                    {
                        MessageBox.Show(flow.FindForm(), "That file could not be read as an image.", "Toolbar Tools",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    setPath(dialog.FileName);
                    refresh();
                }
            };
            clear.Click += (s, e) => { setPath(""); refresh(); };
            flow.Controls.Add(pick);
            flow.Controls.Add(clear);
            return flow;
        }

        // A bold sub-heading inside a card.
        public static void AddHeading(Card card, string text)
        {
            int row = card.NextRow++;
            var label = new Label
            {
                Text = text, Font = Bold, ForeColor = TextColour, BackColor = CardBack, AutoSize = true,
                Anchor = AnchorStyles.Left, Margin = new Padding(0, S(12), 0, S(4))
            };
            card.Rows.Controls.Add(label, 0, row);
            card.Rows.SetColumnSpan(label, 3);
        }

        // label | drop-down list
        public static void AddChoice(Card card, string label, string[] items, int selected, Action<int> onChange)
        {
            int row = card.NextRow++;
            var combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, Font = Normal, Width = S(200),
                Anchor = AnchorStyles.Left, Margin = new Padding(S(4), S(3), S(4), S(3))
            };
            foreach (string item in items) combo.Items.Add(item);
            combo.SelectedIndex = Math.Max(0, Math.Min(items.Length - 1, selected));
            combo.SelectedIndexChanged += (s, e) => { if (onChange != null) onChange(combo.SelectedIndex); };
            card.Rows.Controls.Add(MakeLabel(label, Normal, TextColour), 0, row);
            card.Rows.Controls.Add(combo, 1, row);
            card.Rows.SetColumnSpan(combo, 2);
        }

        public static void AddFull(Card card, Control control)
        {
            int row = card.NextRow++;
            control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            card.Rows.Controls.Add(control, 0, row);
            card.Rows.SetColumnSpan(control, 3);
        }

        public static void AddNote(Card card, string text)
        {
            int row = card.NextRow++;
            var note = MakeLabel(text, Normal, MutedText);
            note.MaximumSize = new Size(S(560), 0);
            card.SizeChanged += (s, e) =>
            {
                int wanted = Math.Max(S(220), card.Width - S(56));
                if (note.MaximumSize.Width != wanted) note.MaximumSize = new Size(wanted, 0);
            };
            card.Rows.Controls.Add(note, 0, row);
            card.Rows.SetColumnSpan(note, 3);
        }

        public static Button MakeButton(string text, bool dark)
        {
            var b = new Button
            {
                Text = text, Font = Normal, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(S(80), S(34)),
                Padding = new Padding(S(8), 0, S(8), 0), Margin = new Padding(S(3)), Cursor = Cursors.Hand,
                BackColor = dark ? DarkButton : Color.FromArgb(250, 250, 252),
                ForeColor = dark ? Color.White : TextColour
            };
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = dark ? DarkButton : Color.FromArgb(205, 205, 210);
            return b;
        }

        public static Button MakeButton(string text) { return MakeButton(text, false); }

        public static TextBox MakeTextBox()
        {
            return new TextBox { BorderStyle = BorderStyle.FixedSingle, Font = Normal, Dock = DockStyle.Fill, Margin = new Padding(S(3)) };
        }
    }

    // Rounded panel with a bold title; rows are added to Rows (label | control | value).
    internal sealed class Card : TableLayoutPanel
    {
        public readonly TableLayoutPanel Rows = new TableLayoutPanel();
        public int NextRow;

        public Card(string title)
        {
            DoubleBuffered = true;
            ColumnCount = 1;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Dock = DockStyle.Fill;
            BackColor = Ui.CardBack;
            Padding = new Padding(Ui.S(12), Ui.S(8), Ui.S(12), Ui.S(10));
            Margin = new Padding(Ui.S(2), Ui.S(4), Ui.S(2), Ui.S(4));

            Controls.Add(new Label
            {
                Text = title, Font = Ui.CardTitle, ForeColor = Ui.TextColour, BackColor = Ui.CardBack,
                AutoSize = true, Margin = new Padding(0, 0, 0, Ui.S(8))
            }, 0, 0);

            Rows.ColumnCount = 3;
            Rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Ui.S(165)));
            Rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            Rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Ui.S(70)));
            Rows.AutoSize = true;
            Rows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Rows.Dock = DockStyle.Fill;
            Rows.BackColor = Ui.CardBack;
            Rows.Margin = Padding.Empty;
            Controls.Add(Rows, 0, 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Ui.CardBorder, 1f))
            using (GraphicsPath path = Ui.Rounded(new RectangleF(0.5f, 0.5f, Math.Max(0, Width - 1f), Math.Max(0, Height - 1f)), Ui.S(8)))
                e.Graphics.DrawPath(pen, path);
        }
    }

    // Flat, bold tabs: grey when idle, white when selected.
    internal sealed class FlatTabs : TabControl
    {
        private readonly bool compact;

        public FlatTabs() : this(false) { }

        // compact = the second row of tabs inside a page
        public FlatTabs(bool compact)
        {
            this.compact = compact;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Dock = DockStyle.Fill;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = compact ? new Size(Ui.S(140), Ui.S(34)) : new Size(Ui.S(150), Ui.S(38));
            Padding = new Point(0, 0);
            Font = Ui.Bold;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(compact ? Color.White : Ui.WindowBack);
            int top = TabCount > 0 ? GetTabRect(0).Bottom : 0;
            var pageRect = new Rectangle(0, top, Width - 1, Math.Max(1, Height - top - 1));
            g.FillRectangle(Brushes.White, pageRect);
            using (var border = new Pen(Color.FromArgb(200, 200, 206)))
            {
                g.DrawRectangle(border, pageRect);
                for (int i = 0; i < TabCount; i++)
                {
                    Rectangle r = GetTabRect(i);
                    bool selected = i == SelectedIndex;
                    using (var brush = new SolidBrush(selected ? Color.White : Ui.TabBack))
                        g.FillRectangle(brush, r);
                    g.DrawRectangle(border, r.X, r.Y, r.Width - 1, r.Height - (selected ? 0 : 1));
                    TextRenderer.DrawText(g, TabPages[i].Text, Font, r, selected ? Ui.TextColour : Ui.MutedText,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    // ===== Integrated player-bar tool controls ======================================
    // One rounded box on MusicBee's toolbar with the Output Device part on the left and the Equaliser part on the
    // right. Each part can show an icon, text, or both. Sizes (in pixels) and colours are set in the settings window.
    // Loads the PNG files chosen as icons (once per file version) so the box can draw them.
    internal static class IconCache
    {
        private static readonly object sync = new object();
        private static readonly Dictionary<string, Bitmap> cache = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

        public static Bitmap Get(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            lock (sync)
            {
                string key = path;
                try { key = path + "|" + File.GetLastWriteTimeUtc(path).Ticks; } catch { }
                Bitmap bitmap;
                if (cache.TryGetValue(key, out bitmap)) return bitmap;
                try
                {
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Image image = Image.FromStream(stream))
                        bitmap = new Bitmap(image);   // a copy, so the file is not kept open
                }
                catch { bitmap = null; }
                cache[key] = bitmap;
                return bitmap;
            }
        }
    }

    internal static class BarHub
    {
        public static Action Refresh;   // asks the box to redraw now (safe from any thread)
    }

    // One pixel/choice setting of the box: name in the settings file, range and default.
    internal sealed class BarDef
    {
        public readonly string Key;
        public readonly string Label;
        public readonly int Min;
        public readonly int Max;
        public readonly int Default;
        public volatile int Value;

        public BarDef(string key, string label, int min, int max, int defaultValue)
        {
            Key = key; Label = label; Min = min; Max = max;
            Default = Math.Max(min, Math.Min(max, defaultValue));
            Value = Default;
        }
    }

    internal static class BarSettings
    {
        public static string Dir;

        public static readonly BarDef BoxHeight = new BarDef("Bar.height", "Box height", 18, 90, Ui.S(26));
        public static readonly BarDef Stacking = new BarDef("Bar.stacking", "Layout", 0, 1, 0);   // 0 side by side, 1 stacked
        public static readonly BarDef CornerRadius = new BarDef("Bar.radius", "Corner radius", 0, 24, 5);
        public static readonly BarDef BoxLength = new BarDef("Bar.length", "Box length", 80, 1400, Ui.S(300));
        public static readonly BarDef Separator = new BarDef("Bar.separator", "Output button length", 15, 85, 50);   // % of the length (side by side) or of the height (stacked)
        public static readonly BarDef OutputMode = new BarDef("Bar.outputmode", "Show", 0, 2, 1);
        public static readonly BarDef EqMode = new BarDef("Bar.eqmode", "Show", 0, 2, 0);
        public static readonly BarDef OutputTextSize = new BarDef("Bar.output.textsize", "Text size", 6, 72, Ui.S(12));
        public static readonly BarDef OutputIconSize = new BarDef("Bar.output.iconsize", "Icon size", 6, 96, Ui.S(16));
        public static readonly BarDef OutputIconStretchHorizontal =
            new BarDef("Bar.output.icon.stretch.horizontal", "Icon stretch horizontally", 25, 200, 100);
        public static readonly BarDef OutputIconStretchVertical =
            new BarDef("Bar.output.icon.stretch.vertical", "Icon stretch vertically", 25, 200, 100);
        public static readonly BarDef EqTextSize = new BarDef("Bar.eq.textsize", "Text size", 6, 72, Ui.S(12));
        public static readonly BarDef EqIconSize = new BarDef("Bar.eq.iconsize", "Icon size", 6, 96, Ui.S(16));
        private static readonly BarDef[] all =
            { BoxHeight, BoxLength, Stacking, Separator, CornerRadius, EqMode,
              OutputIconStretchHorizontal, OutputIconStretchVertical, EqTextSize, EqIconSize };

        // Spacing follows the box height; text and icon sizes are their own settings (pixels).
        public static int Pad { get { return Math.Max(2, (int)Math.Round(BoxHeight.Value * 0.30)); } }
        public static int Gap { get { return Math.Max(2, (int)Math.Round(BoxHeight.Value * 0.24)); } }

        public static readonly string[] StackChoices = { "Side by side", "Stacked vertically" };
        public static readonly string[] ShowChoices = { "Icon and text", "Icon only", "Text only" };
        public static readonly Color DefaultTextColour = Color.FromArgb(96, 96, 96);

        public static volatile int TextColourArgb = Color.FromArgb(96, 96, 96).ToArgb();
        public static volatile bool Locked;
        public static volatile bool CenterText;
        public static Point? Offset;   // centre of the box relative to MusicBee's client area

        public static Color TextColour
        {
            get { return Color.FromArgb(TextColourArgb | unchecked((int)0xFF000000)); }
        }

        private static string FileFor(string key) { return System.IO.Path.Combine(Dir, key); }

        private static string Read(string key)
        {
            try { return SettingsStore.ReadAllText(FileFor(key)).Trim(); }
            catch { return null; }
        }

        private static void Write(string key, string value)
        {
            try { SettingsStore.WriteAllText(FileFor(key), value); }
            catch { }
        }

        private static bool? ReadBool(string key)
        {
            string t = Read(key);
            if (t == null) return null;
            bool b;
            if (bool.TryParse(t, out b)) return b;
            int n;
            if (int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) return n != 0;
            return null;
        }

        // Reads every setting. Settings the old separate boxes stored (lock, colour, centre text, position) are used
        // as the starting values until the combined box saves its own.
        public static void Load()
        {
            if (string.IsNullOrEmpty(Dir)) return;

            foreach (BarDef d in all)
            {
                string t = Read(d.Key);
                int v;
                d.Value = t != null && int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)
                    ? Math.Max(d.Min, Math.Min(d.Max, v))
                    : d.Default;
            }

            TextColourArgb = DefaultTextColour.ToArgb();
            string c = Read("Bar.textcolour") ?? Read("OutputDevice.textcolour");
            int rgb;
            if (c != null)
            {
                c = c.TrimStart('#');
                if (c.Length == 6 && int.TryParse(c, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb))
                    TextColourArgb = rgb | unchecked((int)0xFF000000);
            }

            Locked = ReadBool("Bar.lock") ?? ReadBool("OutputDevice.CaptionBar.positionlock") ??
                     ReadBool("EqualiserPanel.lockposition") ?? false;
            CenterText = ReadBool("Bar.centertext") ?? ReadBool("EqualiserPanel.centertext") ?? false;

            Offset = null;
            string p = Read("Bar.position") ?? Read("OutputDevice.CaptionBar.position");
            if (p != null)
            {
                string[] xy = p.Split(',');
                int x, y;
                if (xy.Length == 2 &&
                    int.TryParse(xy[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out x) &&
                    int.TryParse(xy[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out y) &&
                    x >= 0 && y >= 0)
                    Offset = new Point(x, y);
            }
        }

        private static void Redraw()
        {
            Action refresh = BarHub.Refresh;
            if (refresh != null) refresh();
        }

        public static void Set(BarDef d, int value)
        {
            d.Value = Math.Max(d.Min, Math.Min(d.Max, value));
            Write(d.Key, d.Value.ToString(CultureInfo.InvariantCulture));
            Redraw();
        }

        public static void SetColour(Color colour)
        {
            TextColourArgb = colour.ToArgb() | unchecked((int)0xFF000000);
            Write("Bar.textcolour", (TextColourArgb & 0xFFFFFF).ToString("X6", CultureInfo.InvariantCulture));
            Redraw();
        }

        public static void SetLocked(bool locked)
        {
            Locked = locked;
            Write("Bar.lock", locked ? "1" : "0");
            Redraw();
        }

        public static void SetCenterText(bool centered)
        {
            CenterText = centered;
            Write("Bar.centertext", centered ? "1" : "0");
            Redraw();
        }

        public static void SaveOffset(Point offset)
        {
            offset = new Point(Math.Max(0, offset.X), Math.Max(0, offset.Y));
            Offset = offset;
            Write("Bar.position", offset.X.ToString(CultureInfo.InvariantCulture) + "," + offset.Y.ToString(CultureInfo.InvariantCulture));
        }

        // A pixel number box for one of the settings above.
        public static void AddPixels(Card card, BarDef d)
        {
            Ui.AddNumber(card, d.Label, d.Min, d.Max, d.Value, "px", v => Set(d, v));
        }

        public static void AddPercent(Card card, BarDef d)
        {
            Ui.AddNumber(card, d.Label, d.Min, d.Max, d.Value, "%", v => Set(d, v));
        }

        // Settings that belong to the whole box (both parts).
        public static void AddSharedControls(Card card)
        {
            Ui.AddHeading(card, "Box");
            AddPixels(card, BoxHeight);
            AddPixels(card, BoxLength);
            Ui.AddChoice(card, "Layout", StackChoices, Stacking.Value, i => Set(Stacking, i));
            Ui.AddNumber(card, Separator.Label, Separator.Min, Separator.Max, Separator.Value, "%", v => Set(Separator, v));
            Ui.AddNote(card, "Sets the Output Device button's share of the box; the Preset button fills the remaining space. When stacked, this controls their heights.");
            AddPixels(card, CornerRadius);

            Button change = Ui.MakeButton("Change...");
            Button reset = Ui.MakeButton("Reset");
            var flow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
                BackColor = Ui.CardBack, Margin = Padding.Empty
            };
            flow.Controls.Add(change);
            flow.Controls.Add(reset);
            Ui.AddRow(card, "Text colour", flow);
            Action paint = () =>
            {
                Color c = TextColour;
                change.BackColor = c;
                change.ForeColor = (c.R * 299 + c.G * 587 + c.B * 114) / 1000 > 140 ? Color.Black : Color.White;
            };
            paint();
            change.Click += (s, e) =>
            {
                using (var dialog = new ColorDialog { FullOpen = true, Color = TextColour })
                {
                    if (dialog.ShowDialog(card.FindForm()) != DialogResult.OK) return;
                    SetColour(dialog.Color);
                    paint();
                }
            };
            reset.Click += (s, e) => { SetColour(DefaultTextColour); paint(); };

            Ui.AddCheck(card, "Lock position (all boxes)", Locked, v => SetLocked(v));
            Ui.AddCheck(card, "Center text", CenterText, v => SetCenterText(v));
        }
    }

    // Borderless, rounded, topmost, non-activating box that follows MusicBee's window and hides when MusicBee is not
    // the foreground app. Left part = output device, right part = equaliser preset.
    internal sealed class ToolbarBar : Form
    {
        private sealed class Segment
        {
            public Func<string> GetText;
            public Action<int> Cycle;
            public Func<string> GetIconPath;
            public BarDef Mode;
            public BarDef TextSize;
            public BarDef IconSize;
            public bool Speaker;
            public string Label;
            public string Fallback;
            public string Text = "";
            public Font Font;
            public int FontSize = -1;
            public int X;
            public int Width;
            public int Y;
            public int H;
        }

        private static readonly Color BackNormal = Color.FromArgb(210, 210, 210);
        private static readonly Color BackHover = Color.FromArgb(226, 226, 226);
        private static readonly Color DividerColour = Color.FromArgb(170, 170, 170);
        private static readonly Color BorderColour = Color.FromArgb(150, 150, 150);
        private const TextFormatFlags MeasureFlags =
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        private static readonly Size Unbounded = new Size(int.MaxValue, int.MaxValue);

        private readonly Segment[] segments;
        private readonly Func<bool> shouldStop;
        private readonly Action openSettings;
        private readonly System.Windows.Forms.Timer timer;
        private readonly ToolTip hintTip = new ToolTip();
        private Region roundedRegion;
        private int appliedRadius = -1;
        private Rectangle lastPosition;
        private IntPtr musicBeeWindow;
        private Point mainClientOrigin;
        private Point userOffset;
        private Point dragCursorOffset;
        private bool hasUserOffset;
        private bool pending;
        private bool pendingRight;
        private bool dragging;
        private bool stackedNow;     // Output Device above Equaliser instead of side by side
        private int layoutHeight;    // height the current layout needs
        private int hover = -1;
        private int tipIndex = -2;
        private int wheelAccumulator;
        private int lastWheelStepTick;

        public ToolbarBar(Func<string> outputText, Action<int> outputCycle, Func<string> outputIcon,
            Func<string> eqText, Action<int> eqCycle, Func<string> eqIcon, Func<bool> shouldStop, Action openSettings)
        {
            segments = new[]
            {
                new Segment
                {
                    GetText = outputText, Cycle = outputCycle, GetIconPath = outputIcon, Mode = BarSettings.OutputMode, TextSize = BarSettings.OutputTextSize, IconSize = BarSettings.OutputIconSize,
                    Speaker = true, Label = "Output device", Fallback = "Device unavailable"
                },
                new Segment
                {
                    GetText = eqText, Cycle = eqCycle, GetIconPath = eqIcon, Mode = BarSettings.EqMode, TextSize = BarSettings.EqTextSize, IconSize = BarSettings.EqIconSize,
                    Speaker = false, Label = "Equaliser preset", Fallback = "Preset unavailable"
                }
            };
            this.shouldStop = shouldStop;
            this.openSettings = openSettings;
            if (BarSettings.Offset.HasValue)
            {
                userOffset = BarSettings.Offset.Value;
                hasUserOffset = true;
            }

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = BackNormal;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Size = new Size(Ui.S(300), BarSettings.BoxHeight.Value);

            Resize += (s, e) => UpdateRoundedRegion();
            timer = new System.Windows.Forms.Timer { Interval = 500 };
            timer.Tick += (s, e) => UpdateOverlay();
            Shown += (s, e) =>
            {
                UpdateOverlay();
                timer.Start();
            };
            FormClosed += (s, e) =>
            {
                timer.Stop();
                hintTip.Dispose();
                foreach (Segment seg in segments)
                    if (seg.Font != null) seg.Font.Dispose();
            };
        }

        // Called on the box's own thread so changes show without waiting for the poll.
        public void RefreshNow()
        {
            if (!IsDisposed) UpdateOverlay();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams parameters = base.CreateParams;
                parameters.ExStyle |= 0x00000080 | 0x08000000;   // TOOLWINDOW | NOACTIVATE
                return parameters;
            }
        }

        // ---- layout ----

        private void EnsureFont(Segment seg)
        {
            int size = seg.TextSize.Value;
            if (seg.Font != null && seg.FontSize == size) return;

            Font previous = seg.Font;
            seg.Font = new Font("Segoe UI", (float)size, FontStyle.Bold, GraphicsUnit.Pixel);
            seg.FontSize = size;
            if (previous != null) previous.Dispose();
        }

        // Reads the current texts, works out where each part goes and returns the width of the whole box.
        private int ComputeLayout()
        {
            bool stacked = BarSettings.Stacking.Value == 1;
            int rowHeight = BarSettings.BoxHeight.Value;
            int length = BarSettings.BoxLength.Value;
            int percent = BarSettings.Separator.Value;

            foreach (Segment seg in segments)
            {
                string text = null;
                try { text = seg.GetText(); } catch { }
                seg.Text = string.IsNullOrWhiteSpace(text) ? seg.Fallback : text.Trim();
                EnsureFont(seg);
            }

            // The box length and height are fixed by the settings; the separator splits them between the two parts
            // (left | right when side by side, top / bottom when stacked). Long texts are shortened with "...".
            stackedNow = stacked;
            Segment first = segments[0];
            Segment second = segments[1];
            if (stacked)
            {
                int total = rowHeight * 2;
                layoutHeight = total;
                int split = Math.Max(Ui.S(14), Math.Min(total - Ui.S(14), (int)Math.Round(total * percent / 100.0)));
                first.X = 1; first.Width = length - 2; first.Y = 1; first.H = split - 1;
                second.X = 1; second.Width = length - 2; second.Y = split; second.H = total - split - 1;
            }
            else
            {
                layoutHeight = rowHeight;
                int inner = length - 2;
                int split = Math.Max(Ui.S(20), Math.Min(inner - Ui.S(20), (int)Math.Round(inner * percent / 100.0)));
                first.X = 1; first.Width = split;
                second.X = 1 + split; second.Width = inner - split;
                first.Y = 1; first.H = rowHeight - 2;
                second.Y = 1; second.H = rowHeight - 2;
            }
            return length;
        }

        private int SegmentAt(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return -1;
            for (int i = segments.Length - 1; i >= 0; i--)
                if (stackedNow ? y >= segments[i].Y : x >= segments[i].X) return i;
            return 0;
        }

        // ---- painting ----

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Color fore = BarSettings.TextColour;
            int pad = BarSettings.Pad;
            int gap = BarSettings.Gap;

            for (int i = 0; i < segments.Length; i++)
            {
                Segment seg = segments[i];
                var rect = new Rectangle(seg.X, seg.Y, seg.Width, seg.H);
                if (i == hover)
                    using (var brush = new SolidBrush(BackHover)) g.FillRectangle(brush, rect);

                bool outputDevice = i == 0;
                int mode = seg.Mode.Value;
                int icon = seg.IconSize.Value;
                bool showIcon = outputDevice || mode != 2;
                bool showText = !outputDevice && mode != 1;
                int iconWidth = outputDevice
                    ? Math.Min((int)(rect.Width * 0.9f),
                        (int)(Math.Min(rect.Width, rect.Height) * 0.58f *
                            BarSettings.OutputIconStretchHorizontal.Value / 100f))
                    : icon;
                int iconHeight = outputDevice
                    ? Math.Min((int)(rect.Height * 0.9f),
                        (int)(Math.Min(rect.Width, rect.Height) * 0.58f *
                            BarSettings.OutputIconStretchVertical.Value / 100f))
                    : icon;
                int x = showIcon && !showText ? rect.X + (rect.Width - iconWidth) / 2 : rect.X + pad;

                if (showIcon)
                {
                    var iconRect = new Rectangle(x, rect.Y + (rect.Height - iconHeight) / 2,
                        iconWidth, iconHeight);
                    Bitmap custom = null;
                    try { custom = IconCache.Get(seg.GetIconPath == null ? null : seg.GetIconPath()); } catch { }
                    if (custom != null) DrawCustomIcon(g, custom, iconRect, outputDevice);
                    else DrawIcon(g, seg.Speaker, iconRect, fore);
                    x += iconWidth + (showText ? gap : 0);
                }
                if (showText)
                {
                    var textRect = new Rectangle(x, rect.Y, Math.Max(1, rect.Right - pad - x), rect.Height);
                    TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | MeasureFlags |
                        (BarSettings.CenterText ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left);
                    TextRenderer.DrawText(g, seg.Text, seg.Font, textRect, fore, flags);
                }
                if (i > 0)
                    using (var pen = new Pen(DividerColour))
                    {
                        if (stackedNow) g.DrawLine(pen, 4, seg.Y, Width - 5, seg.Y);
                        else g.DrawLine(pen, seg.X, 4, seg.X, Height - 5);
                    }
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(BorderColour, 1f))
            using (GraphicsPath border = BoxPath(new RectangleF(
                0.5f, 0.5f, Math.Max(0, Width - 1f), Math.Max(0, Height - 1f)), BarSettings.CornerRadius.Value))
                g.DrawPath(pen, border);
        }

        // A PNG the user chose, scaled to fit the icon square without stretching.
        private static void DrawCustomIcon(Graphics g, Image image, Rectangle r, bool stretch)
        {
            if (stretch)
            {
                GraphicsState stretchedState = g.Save();
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(image, r);
                g.Restore(stretchedState);
                return;
            }

            float scale = Math.Min(r.Width / (float)image.Width, r.Height / (float)image.Height);
            int w = Math.Max(1, (int)Math.Round(image.Width * scale));
            int h = Math.Max(1, (int)Math.Round(image.Height * scale));
            var dest = new Rectangle(r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h);
            GraphicsState state = g.Save();
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(image, dest);
            g.Restore(state);
        }

        // Speaker (output device) or four equaliser bars, drawn on a 24 x 24 grid.
        private static void DrawIcon(Graphics g, bool speaker, Rectangle r, Color colour)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            g.ScaleTransform(r.Width / 24f, r.Height / 24f);
            using (var pen = new Pen(colour, 2f))
            using (var brush = new SolidBrush(colour))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                if (speaker)
                {
                    g.FillPolygon(brush, new[]
                    {
                        new PointF(3, 9), new PointF(7, 9), new PointF(12, 5),
                        new PointF(12, 19), new PointF(7, 15), new PointF(3, 15)
                    });
                    g.DrawArc(pen, 8f, 8f, 8f, 8f, -50f, 100f);
                    g.DrawArc(pen, 4f, 4f, 16f, 16f, -50f, 100f);
                }
                else
                {
                    g.DrawLine(pen, 4f, 15f, 4f, 9f);
                    g.DrawLine(pen, 9f, 18f, 9f, 5f);
                    g.DrawLine(pen, 14f, 13f, 14f, 7f);
                    g.DrawLine(pen, 19f, 17f, 19f, 6f);
                }
            }
            g.Restore(state);
        }

        // Rounded rectangle; the radius is limited to half the box and 0 gives square corners.
        private static GraphicsPath BoxPath(RectangleF bounds, int radius)
        {
            float r = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f);
            if (r < 1f)
            {
                var square = new GraphicsPath();
                square.AddRectangle(bounds);
                return square;
            }
            return Ui.Rounded(bounds, r);
        }

        private void UpdateRoundedRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            appliedRadius = BarSettings.CornerRadius.Value;
            Region next;
            using (GraphicsPath path = BoxPath(new RectangleF(0, 0, Width, Height), appliedRadius))
                next = new Region(path);
            Region previous = roundedRegion;
            roundedRegion = next;
            Region = next;
            if (previous != null) previous.Dispose();
            Invalidate();
        }

        // ---- mouse: wheel changes the part under the pointer, drag moves, right-click opens the settings ----

        private string TipFor(int index)
        {
            Segment seg = segments[index];
            return seg.Label + ": " + seg.Text + "\nScroll: previous / next\nRight-click: settings" +
                   (BarSettings.Locked ? "" : "\nDrag: move");
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right)
            {
                pendingRight = true;
                Capture = true;
                return;
            }
            if (e.Button != MouseButtons.Left || BarSettings.Locked) return;
            pending = true;
            dragging = false;
            dragCursorOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
            Capture = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int index = SegmentAt(e.X, e.Y);
            if (!pending && index != hover)
            {
                hover = index;
                Invalidate();
            }
            if (!pending && index >= 0 && index != tipIndex)
            {
                tipIndex = index;
                hintTip.SetToolTip(this, TipFor(index));
            }

            if (BarSettings.Locked || !pending || (Control.MouseButtons & MouseButtons.Left) == 0) return;
            Point cursor = Cursor.Position;
            int tx = Math.Max(1, SystemInformation.DragSize.Width / 2);
            int ty = Math.Max(1, SystemInformation.DragSize.Height / 2);
            if (!dragging &&
                (Math.Abs(cursor.X - (Left + dragCursorOffset.X)) >= tx ||
                 Math.Abs(cursor.Y - (Top + dragCursorOffset.Y)) >= ty))
                dragging = true;
            if (!dragging) return;

            int left = cursor.X - dragCursorOffset.X;
            int top = cursor.Y - dragCursorOffset.Y;
            Location = new Point(left, top);
            userOffset = new Point(left + Width / 2 - mainClientOrigin.X, top + Height / 2 - mainClientOrigin.Y);
            hasUserOffset = true;
            lastPosition = Bounds;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != -1) { hover = -1; Invalidate(); }
            tipIndex = -2;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Right)
            {
                bool clicked = pendingRight && ClientRectangle.Contains(e.Location);
                pendingRight = false;
                Capture = false;
                if (clicked && openSettings != null) openSettings();
                return;
            }
            if (e.Button != MouseButtons.Left) return;

            bool wasDragging = dragging;
            pending = false;
            dragging = false;
            Capture = false;
            if (wasDragging) BarSettings.SaveOffset(userOffset);
        }

        // Wheel down = next, wheel up = previous. Touchpads send many small deltas, so one step needs a full notch
        // (120) and steps are spaced at least 150 ms apart.
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int index = SegmentAt(e.X, e.Y);
            if (index < 0) return;

            wheelAccumulator += e.Delta;
            if (Math.Abs(wheelAccumulator) < 120) return;
            int direction = wheelAccumulator < 0 ? 1 : -1;
            wheelAccumulator = 0;
            int now = Environment.TickCount;
            if (unchecked(now - lastWheelStepTick) < 150) return;
            lastWheelStepTick = now;

            try { segments[index].Cycle(direction); } catch { }
        }

        // ---- follow MusicBee's window ----

        private void UpdateOverlay()
        {
            if (shouldStop())
            {
                Close();
                return;
            }

            int wantedWidth = ComputeLayout();
            int wantedHeight = layoutHeight;
            Cursor = BarSettings.Locked ? Cursors.Default : Cursors.Hand;
            if (Width != wantedWidth || Height != wantedHeight) Size = new Size(wantedWidth, wantedHeight);
            if (appliedRadius != BarSettings.CornerRadius.Value) UpdateRoundedRegion();
            tipIndex = -2;
            Invalidate();

            if (musicBeeWindow == IntPtr.Zero || !IsWindow(musicBeeWindow))
                musicBeeWindow = Process.GetCurrentProcess().MainWindowHandle;
            IntPtr mainWindow = musicBeeWindow;
            if (mainWindow == IntPtr.Zero || IsIconic(mainWindow) || !IsWindowVisible(mainWindow))
            {
                Hide();
                return;
            }

            // Only show while MusicBee (or this box) is the foreground app.
            IntPtr foregroundRoot = GetAncestor(GetForegroundWindow(), 3);
            IntPtr musicBeeRoot = GetAncestor(mainWindow, 3);
            if (foregroundRoot != musicBeeRoot)
            {
                Hide();
                return;
            }

            NativeRect clientBounds;
            if (!GetClientRect(mainWindow, out clientBounds)) { Hide(); return; }
            NativePoint origin = new NativePoint();
            if (!ClientToScreen(mainWindow, ref origin)) { Hide(); return; }

            int clientWidth = clientBounds.Right - clientBounds.Left;
            int clientHeight = clientBounds.Bottom - clientBounds.Top;
            mainClientOrigin = new Point(origin.X, origin.Y);

            const int toolbarBandHeight = 48;
            int centerX = hasUserOffset ? origin.X + userOffset.X : origin.X + (int)(clientWidth * 0.55);
            int centerY = hasUserOffset ? origin.Y + userOffset.Y : origin.Y + toolbarBandHeight / 2;
            int left = centerX - Width / 2;
            int top = centerY - Height / 2;
            left = Math.Max(origin.X, Math.Min(left, origin.X + clientWidth - Width));
            top = Math.Max(origin.Y, Math.Min(top, origin.Y + clientHeight - Height));
            var newPosition = new Rectangle(left, top, Width, Height);

            if (!dragging && newPosition != lastPosition)
            {
                SetWindowPos(Handle, new IntPtr(-1), newPosition.X, newPosition.Y,
                    newPosition.Width, newPosition.Height, 0x0010 | 0x0040);
                lastPosition = newPosition;
            }
            if (!Visible) Show();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint { public int X, Y; }

        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr windowHandle, uint flags);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr windowHandle);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr windowHandle);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr windowHandle);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool GetClientRect(IntPtr windowHandle, out NativeRect rect);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool ClientToScreen(IntPtr windowHandle, ref NativePoint point);
        [DllImport("user32.dll", SetLastError = true)] private static extern bool SetWindowPos(IntPtr windowHandle, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
    }

    // ===== EqualiserPanelModule.cs =====================================
    internal sealed class EqualiserPanelModule
    {
        private MusicBeeApiInterface mbApiInterface;

        private Thread toolbarOverlayThread;
        private ToolbarOverlay toolbarOverlay;
        private volatile bool toolbarOverlayStopping;
        private Point? savedToolbarCenter;
        private bool lockToolbarPosition;
        private bool centerPresetText;
        private const int DefaultPanelHeightPixels = 56;
        private const int MinimumPanelHeightPixels = 40;
        private const int MaximumPanelHeightPixels = 400;
        private int panelHeightPixels = DefaultPanelHeightPixels;
        private const int DefaultOverlayFontSize = 9;
        private const int MinimumOverlayFontSize = 6;
        private const int MaximumOverlayFontSize = 24;
        private volatile int overlayFontSize = DefaultOverlayFontSize;
        private string storagePath;
        private const string MusicBeePresetHolderType = "#=zGoHxPKM_Q6D3vbc_wFPi26lao49D+#=zBG7LcXQ=";
        private const string MusicBeePresetHolderField = "#=zhJScViB0_JQBEOO4WA==";

        public void Init(MusicBeeApiInterface api)
        {
            mbApiInterface = api;
            try { storagePath = mbApiInterface.Setting_GetPersistentStoragePath(); } catch { }
            try { musicBeeMainWindow = mbApiInterface.MB_GetWindowHandle(); } catch { }
            LoadEqSlots();
            panelHeightPixels = LoadPanelHeight();
            overlayFontSize = LoadOverlayFontSize();
            savedToolbarCenter = LoadToolbarCenter();
            lockToolbarPosition = LoadBooleanSetting("EqualiserPanel.lockposition", false);
            centerPresetText = LoadBooleanSetting("EqualiserPanel.centertext", false);
            // the combined toolbar box (see ToolbarBar) shows the preset; no separate overlay is started
        }

        // ---- feeds the combined toolbar box ----

        internal string BarText() { return GetOverlayText(); }
        internal void BarCycle(int direction) { CycleEqualiserPreset(direction); }
        internal string BarIconPath()
        {
            int slot = shownSlot;
            return slot >= 0 && slot < EqSlotCount ? eqSlots[slot].IconPath : null;
        }
        internal int OverlayFontSize { get { return overlayFontSize; } }

        // Appearance settings of the Equaliser part of the combined box.
        public void AddSegmentSettings(Card card)
        {
            Ui.AddChoice(card, "Show", BarSettings.ShowChoices, BarSettings.EqMode.Value, i => BarSettings.Set(BarSettings.EqMode, i));
            BarSettings.AddPixels(card, BarSettings.EqTextSize);
            BarSettings.AddPixels(card, BarSettings.EqIconSize);
        }

        // Preset files: one line per preset, "+" adds another.
        public void BuildSetupCards(Control stack)
        {
            try
            {
                Card presets = Ui.NewCard(stack, "Equaliser Presets");
                Ui.AddNote(presets, "Add equaliser presets (.sde files) from any folder. Click the Presets cell or scroll the mouse wheel over the integrated player-bar box to step through the lines that have Cycle ticked. Use + to add another line.");
                BuildSlotRows(presets);
            }
            catch (Exception ex) { Trace("Settings failed: " + ex); }
        }

        // Re-reads every setting (after Reset or Load in the settings window).
        public void ReloadSettings()
        {
            for (int i = 0; i < EqSlotCount; i++)
            {
                eqSlots[i].Label = "";
                eqSlots[i].FilePath = "";
                eqSlots[i].IncludeInRotation = true;
                eqSlots[i].IconPath = "";
            }
            currentEqSlot = -1;
            LoadEqSlots();
            eqReapplyPending = false;
            panelHeightPixels = LoadPanelHeight();
            overlayFontSize = LoadOverlayFontSize();
            lockToolbarPosition = LoadBooleanSetting("EqualiserPanel.lockposition", false);
            centerPresetText = LoadBooleanSetting("EqualiserPanel.centertext", false);
            ToolbarOverlay overlayNow = toolbarOverlay;
            if (overlayNow != null && !overlayNow.IsDisposed)
            {
                overlayNow.SetPositionLocked(lockToolbarPosition);
                overlayNow.SetCenterText(centerPresetText);
            }
            RefreshOverlayNow();
        }

        public void SaveSettings()
        {
            try
            {
                string dir = !string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath();
                SettingsStore.WriteAllText(Path.Combine(dir, "EqualiserPanel.height"),
                    panelHeightPixels.ToString(CultureInfo.InvariantCulture));
                SettingsStore.WriteAllText(Path.Combine(dir, "EqualiserPanel.overlayfont"),
                    overlayFontSize.ToString(CultureInfo.InvariantCulture));
                SaveBooleanSetting(Path.Combine(dir, "EqualiserPanel.lockposition"), lockToolbarPosition);
                SaveBooleanSetting(Path.Combine(dir, "EqualiserPanel.centertext"), centerPresetText);
            }
            catch (Exception ex) { Trace("SaveSettings failed: " + ex.Message); }
            SaveEqSlots();

            // The former floating caption-bar overlay is disabled; controls are rendered in PlayerBarInMainPlayer.
        }
        public void Close(PluginCloseReason reason)
        {
            StopToolbarOverlay();
        }
        public void Uninstall() { }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            HandleEqNotification(type);
            if (type == NotificationType.PlayerEqualiserOnOffChanged ||
                type == NotificationType.PluginStartup)
            {
                if (type == NotificationType.PluginStartup)
                    Trace("PluginStartup; integrated toolbar controls ready");
            }
        }

        private void Trace(string message)
        {
            PluginLog.Message("Equaliser Panel: " + message);
        }




        private void StartToolbarOverlay()
        {
            toolbarOverlayStopping = false;
            toolbarOverlayThread = new Thread(() =>
            {
                toolbarOverlay = new ToolbarOverlay(
                    GetOverlayText,
                    () => toolbarOverlayStopping,
                    CycleEqualiserPreset,
                    savedToolbarCenter,
                    SaveToolbarCenter,
                    () => overlayFontSize,
                    lockToolbarPosition,
                    centerPresetText);
                Application.Run(toolbarOverlay);
                toolbarOverlay = null;
            })
            {
                IsBackground = true,
                Name = "Equaliser Panel Caption Bar"
            };
            toolbarOverlayThread.SetApartmentState(ApartmentState.STA);
            toolbarOverlayThread.Start();
        }

        private Point? LoadToolbarCenter()
        {
            try
            {
                string path = Path.Combine(mbApiInterface.Setting_GetPersistentStoragePath(),
                    "EqualiserPanel.CaptionBar.position");
                string[] values = SettingsStore.ReadAllText(path).Split(',');
                int x;
                int y;
                if (values.Length == 2 &&
                    int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out x) &&
                    int.TryParse(values[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out y) &&
                    x >= 0 && y >= 0)
                    return new Point(x, y);
            }
            catch { }

            return null;
        }

        private void SaveToolbarCenter(Point center)
        {
            try
            {
                string path = Path.Combine(mbApiInterface.Setting_GetPersistentStoragePath(),
                    "EqualiserPanel.CaptionBar.position");
                SettingsStore.WriteAllText(path,
                    center.X.ToString(CultureInfo.InvariantCulture) + "," +
                    center.Y.ToString(CultureInfo.InvariantCulture));
                savedToolbarCenter = center;
            }
            catch (Exception ex)
            {
                Trace("Toolbar position save failed: " + ex.Message);
            }
        }

        private bool LoadBooleanSetting(string fileName, bool defaultValue)
        {
            try
            {
                string path = Path.Combine(!string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath(), fileName);
                if (!SettingsStore.Exists(path)) return defaultValue;

                string text = SettingsStore.ReadAllText(path).Trim();
                if (bool.TryParse(text, out bool value)) return value;
                if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeric))
                    return numeric != 0;
            }
            catch { }
            return defaultValue;
        }

        private void SaveBooleanSetting(string path, bool value)
        {
            SettingsStore.WriteAllText(path, value.ToString(CultureInfo.InvariantCulture));
        }

        private volatile string overlayNotice;
        private long overlayNoticeUntilTicks;

        // Preset name for the overlay; a short-lived notice (e.g. "OPEN EQUALISER") wins while it is active.
        private string GetOverlayText()
        {
            string notice = overlayNotice;
            if (!string.IsNullOrEmpty(notice) &&
                DateTime.UtcNow.Ticks < Interlocked.Read(ref overlayNoticeUntilTicks))
                return notice;
            return FindPresetText();
        }

        private void ShowOverlayNotice(string text, int milliseconds)
        {
            overlayNotice = text;
            Interlocked.Exchange(ref overlayNoticeUntilTicks, DateTime.UtcNow.AddMilliseconds(milliseconds).Ticks);
            RefreshOverlayNow();
        }

        private void RefreshOverlayNow()
        {
            Action refreshBar = BarHub.Refresh;
            if (refreshBar != null) refreshBar();
            ToolbarOverlay overlay = toolbarOverlay;
            if (overlay == null || overlay.IsDisposed || !overlay.IsHandleCreated) return;

            try { overlay.BeginInvoke((Action)(() => overlay.RefreshNow())); }
            catch { }
        }

        private void StopToolbarOverlay()
        {
            toolbarOverlayStopping = true;
            ToolbarOverlay overlay = toolbarOverlay;
            if (overlay == null || overlay.IsDisposed || !overlay.IsHandleCreated) return;

            try
            {
                overlay.BeginInvoke((Action)(() => overlay.Close()));
            }
            catch { }
        }

        private sealed class ToolbarOverlay : Form
        {
            private readonly Func<string> getPresetName;
            private readonly Func<bool> shouldStop;
            private readonly Action<int> cyclePreset;
            private readonly Action<Point> saveCenter;
            private readonly Func<int> getFontSize;
            private bool positionLocked;
            private bool centerText;
            // Draws its text centred by the real visible pixels (ink), not by the font's line box.
            // This keeps symbols/emoji (which come from fallback fonts with odd bearings) visually centred.
            private sealed class InkLabel : Control
            {
                private const TextFormatFlags MeasureFlags = TextFormatFlags.Left | TextFormatFlags.Top |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
                public bool CenterText { get; set; }
                private Rectangle ink;
                private Size lineBox;
                private bool inkValid;

                public InkLabel()
                {
                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                             ControlStyles.SupportsTransparentBackColor, true);
                }

                protected override void OnTextChanged(EventArgs e) { inkValid = false; base.OnTextChanged(e); Invalidate(); }
                protected override void OnFontChanged(EventArgs e) { inkValid = false; base.OnFontChanged(e); Invalidate(); }

                private void EnsureInk()
                {
                    if (inkValid) return;
                    inkValid = true;
                    string text = Text ?? "";
                    lineBox = TextRenderer.MeasureText(text, Font, new Size(int.MaxValue, int.MaxValue), MeasureFlags);
                    ink = new Rectangle(0, 0, lineBox.Width, lineBox.Height);
                    if (text.Length == 0 || lineBox.Width <= 0 || lineBox.Height <= 0) return;
                    try
                    {
                        const int margin = 8;
                        using (var bmp = new Bitmap(lineBox.Width + margin * 2, lineBox.Height + margin * 2))
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Color.White);
                            TextRenderer.DrawText(g, text, Font, new Point(margin, margin), Color.Black, Color.White, MeasureFlags);
                            int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
                            for (int y = 0; y < bmp.Height; y++)
                                for (int x = 0; x < bmp.Width; x++)
                                {
                                    Color c = bmp.GetPixel(x, y);
                                    if (c.R + c.G + c.B < 600)
                                    {
                                        if (x < minX) minX = x;
                                        if (x > maxX) maxX = x;
                                        if (y < minY) minY = y;
                                        if (y > maxY) maxY = y;
                                    }
                                }
                            if (maxX >= minX && maxY >= minY)
                                ink = new Rectangle(minX - margin, minY - margin, maxX - minX + 1, maxY - minY + 1);
                        }
                    }
                    catch { }
                }

                public override Size GetPreferredSize(Size proposedSize)
                {
                    EnsureInk();
                    return new Size(ink.Width + Padding.Horizontal, Math.Max(ink.Height, lineBox.Height) + Padding.Vertical);
                }

                protected override void OnPaintBackground(PaintEventArgs e) { }

                protected override void OnPaint(PaintEventArgs e)
                {
                    using (var brush = new SolidBrush(BackColor)) e.Graphics.FillRectangle(brush, ClientRectangle);
                    if (string.IsNullOrEmpty(Text)) return;
                    EnsureInk();
                    Rectangle area = ClientRectangle;
                    if (ink.Width + Padding.Horizontal > area.Width)
                    {
                        Rectangle padded = new Rectangle(area.X + Padding.Left, area.Y, Math.Max(1, area.Width - Padding.Horizontal), area.Height);
                        TextRenderer.DrawText(e.Graphics, Text, Font, padded, ForeColor, BackColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                        return;
                    }
                    int x = area.X + ((CenterText) ? ((area.Width - ink.Width) / 2 - ink.X) : (Padding.Left - ink.X));
                    int y = area.Y + (area.Height - ink.Height) / 2 - ink.Y;
                    if (!CenterText)
                    {
                        Rectangle textArea = new Rectangle(area.X + Padding.Left, area.Y, Math.Max(1, area.Width - Padding.Horizontal), area.Height);
                        TextRenderer.DrawText(e.Graphics, Text, Font, textArea, ForeColor, BackColor,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                        return;
                    }
                    TextRenderer.DrawText(e.Graphics, Text, Font, new Point(x, y), ForeColor, BackColor, MeasureFlags);
                }
            }

            private readonly InkLabel presetText;
            private readonly System.Windows.Forms.Timer positionTimer;
            private Region roundedRegion;
            private Rectangle lastPosition;
            private IntPtr musicBeeWindow;
            private Point mainClientOrigin;
            private Point userOffset;
            private Point dragCursorOffset;
            private bool hasUserOffset;
            private bool dragging;
            private bool pendingClick;
            private bool pendingRightClick;
            private bool hovering;
            private bool pressed;
            private readonly ToolTip hintTip = new ToolTip();
            private static readonly Color NormalColour = Color.FromArgb(210, 210, 210);
            private static readonly Color HoverColour = Color.FromArgb(226, 226, 226);
            private static readonly Color PressedColour = Color.FromArgb(186, 186, 186);

            public ToolbarOverlay(Func<string> getPresetName, Func<bool> shouldStop, Action<int> cyclePreset,
                Point? initialCenter, Action<Point> saveCenter, Func<int> getFontSize,
                bool lockPosition, bool centerText)
            {
                this.getFontSize = getFontSize;
                this.getPresetName = getPresetName;
                this.shouldStop = shouldStop;
                this.cyclePreset = cyclePreset;
                this.saveCenter = saveCenter;
                this.positionLocked = lockPosition;
                this.centerText = centerText;
                if (initialCenter.HasValue)
                {
                    userOffset = initialCenter.Value;
                    hasUserOffset = true;
                }
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                TopMost = true;
                BackColor = Color.FromArgb(210, 210, 210);
                Padding = new Padding(1);
                DoubleBuffered = true;
                Size = new Size(280, 24);

                presetText = new InkLabel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.FromArgb(210, 210, 210),
                    ForeColor = Color.FromArgb(96, 96, 96),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Padding = new Padding(2, 0, 2, 0),
                    Margin = Padding.Empty,
                    CenterText = centerText
                };
                Controls.Add(presetText);
                EnableDragging(this);
                EnableDragging(presetText);
                hintTip.SetToolTip(presetText, "Scroll: previous / next preset\nRight-click: settings\nDrag: move");
                MouseEnter += (s, e) => SetHover(true);
                MouseLeave += (s, e) => SetHover(IsCursorInside());
                presetText.MouseEnter += (s, e) => SetHover(true);
                presetText.MouseLeave += (s, e) => SetHover(IsCursorInside());
                Resize += (s, e) => UpdateRoundedRegion();
                UpdateRoundedRegion();

                positionTimer = new System.Windows.Forms.Timer { Interval = 500 };
                positionTimer.Tick += (s, e) => UpdateOverlay();
                Shown += (s, e) =>
                {
                    UpdateOverlay();
                    positionTimer.Start();
                };
                FormClosed += (s, e) =>
                {
                    positionTimer.Stop();
                    hintTip.Dispose();
                };
            }

            // Called on the overlay's thread after a click so the new preset shows without waiting for the poll.
            public void RefreshNow()
            {
                if (!IsDisposed) UpdateOverlay();
            }

            private bool IsCursorInside()
            {
                return Bounds.Contains(Cursor.Position);
            }

            private void SetHover(bool value)
            {
                if (hovering == value) return;
                hovering = value;
                ApplyVisualState();
            }

            private void ApplyVisualState()
            {
                Color colour = pressed ? PressedColour : hovering ? HoverColour : NormalColour;
                BackColor = colour;
                presetText.BackColor = colour;
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams parameters = base.CreateParams;
                    parameters.ExStyle |= 0x00000080 | 0x08000000;
                    return parameters;
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(150, 150, 150), 1f))
                using (GraphicsPath borderPath = CreateRoundedPath(new RectangleF(
                    0.5f, 0.5f, Math.Max(0, Width - 1f), Math.Max(0, Height - 1f)), 5f))
                    e.Graphics.DrawPath(pen, borderPath);
            }

            private void UpdateRoundedRegion()
            {
                if (Width <= 0 || Height <= 0) return;

                Region nextRegion;
                using (GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), 5f))
                    nextRegion = new Region(path);

                Region previousRegion = roundedRegion;
                roundedRegion = nextRegion;
                Region = nextRegion;
                previousRegion?.Dispose();
                Invalidate();
            }

            private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
            {
                float diameter = radius * 2;
                var path = new GraphicsPath();
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }

            public void SetPositionLocked(bool locked)
            {
                positionLocked = locked;
                if (positionLocked)
                {
                    Cursor = Cursors.Default;
                    presetText.Cursor = Cursors.Default;
                }
                else
                {
                    Cursor = Cursors.Hand;
                    presetText.Cursor = Cursors.Hand;
                }
            }

            public void SetCenterText(bool centered)
            {
                centerText = centered;
                if (presetText != null)
                {
                    presetText.CenterText = centered;
                    presetText.Invalidate();
                }
            }

            private void EnableDragging(Control control)
            {
                control.Cursor = Cursors.Hand;
                control.MouseDown += BeginDrag;
                control.MouseMove += DragMove;
                control.MouseUp += EndDrag;
                control.MouseWheel += OnWheel;
            }

            private int wheelAccumulator;
            private int lastWheelStepTick;

            // Wheel down = next preset, wheel up = previous. Touchpads send many small deltas, so one step needs a
            // full notch (120) and steps are spaced at least 150 ms apart.
            private void OnWheel(object sender, MouseEventArgs e)
            {
                wheelAccumulator += e.Delta;
                if (Math.Abs(wheelAccumulator) < 120) return;

                int direction = wheelAccumulator < 0 ? 1 : -1;
                wheelAccumulator = 0;
                int now = Environment.TickCount;
                if (unchecked(now - lastWheelStepTick) < 150) return;

                lastWheelStepTick = now;
                cyclePreset(direction);
            }

            private void BeginDrag(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    pendingRightClick = true;
                    pressed = true;
                    ApplyVisualState();
                    ((Control)sender).Capture = true;
                    return;
                }

                if (e.Button != MouseButtons.Left) return;
                if (positionLocked) return;

                pendingClick = true;
                dragging = false;
                dragCursorOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
                ((Control)sender).Capture = true;
            }

            private void DragMove(object sender, MouseEventArgs e)
            {
                if (positionLocked) return;
                if (!pendingClick || (Control.MouseButtons & MouseButtons.Left) == 0) return;

                Point cursor = Cursor.Position;
                int dragThresholdX = Math.Max(1, SystemInformation.DragSize.Width / 2);
                int dragThresholdY = Math.Max(1, SystemInformation.DragSize.Height / 2);
                if (!dragging &&
                    (Math.Abs(cursor.X - (Left + dragCursorOffset.X)) >= dragThresholdX ||
                     Math.Abs(cursor.Y - (Top + dragCursorOffset.Y)) >= dragThresholdY))
                    dragging = true;
                if (!dragging) return;

                int left = cursor.X - dragCursorOffset.X;
                int top = cursor.Y - dragCursorOffset.Y;
                Location = new Point(left, top);
                userOffset = new Point(
                    left + Width / 2 - mainClientOrigin.X,
                    top + Height / 2 - mainClientOrigin.Y);
                hasUserOffset = true;
                lastPosition = Bounds;
            }

            private void EndDrag(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    // Only count it as a click if the button is released over the overlay.
                    bool rightClicked = pendingRightClick && IsCursorInside();
                    pendingRightClick = false;
                    pressed = false;
                    ((Control)sender).Capture = false;
                    ApplyVisualState();
                    if (rightClicked) SettingsWindow.Request?.Invoke();   // right-click opens the settings window
                    return;
                }

                if (e.Button != MouseButtons.Left) return;
                if (positionLocked) return;
                bool positionChanged = dragging;
                pendingClick = false;
                dragging = false;
                ((Control)sender).Capture = false;
                if (positionChanged)
                    saveCenter(userOffset);
            }

            private void UpdateOverlay()
            {
                if (shouldStop())
                {
                    Close();
                    return;
                }

                try
                {
                    float desiredSize = getFontSize();
                    if (desiredSize >= 6f && Math.Abs(presetText.Font.Size - desiredSize) > 0.01f)
                    {
                        Font oldFont = presetText.Font;
                        presetText.Font = new Font("Segoe UI", desiredSize, FontStyle.Bold);
                        oldFont.Dispose();
                    }
                }
                catch { }

                string presetName = null;
                try { presetName = getPresetName(); } catch { }
                string displayText = string.IsNullOrWhiteSpace(presetName)
                    ? "Preset unavailable"
                    : presetName.Trim().ToUpperInvariant();
                if (!string.Equals(presetText.Text, displayText, StringComparison.Ordinal))
                    presetText.Text = displayText;

                if (musicBeeWindow == IntPtr.Zero || !IsWindow(musicBeeWindow))
                    musicBeeWindow = Process.GetCurrentProcess().MainWindowHandle;
                IntPtr mainWindow = musicBeeWindow;
                if (mainWindow == IntPtr.Zero || IsIconic(mainWindow) || !IsWindowVisible(mainWindow))
                {
                    Hide();
                    return;
                }

                IntPtr foregroundRoot = GetAncestor(GetForegroundWindow(), 3);
                IntPtr musicBeeRoot = GetAncestor(mainWindow, 3);
                if (foregroundRoot != musicBeeRoot)
                {
                    Hide();
                    return;
                }

                NativeRect clientBounds;
                if (!GetClientRect(mainWindow, out clientBounds))
                {
                    Hide();
                    return;
                }

                NativePoint origin = new NativePoint();
                if (!ClientToScreen(mainWindow, ref origin))
                {
                    Hide();
                    return;
                }

                int clientWidth = clientBounds.Right - clientBounds.Left;
                int clientHeight = clientBounds.Bottom - clientBounds.Top;
                mainClientOrigin = new Point(origin.X, origin.Y);
                int maximumWidth = Math.Min(320, Math.Max(120, (int)(clientWidth * 0.14)));
                // Size the box from the label's own layout (padding included) so the text sits centred in it,
                // including symbols/emoji that a separate measurement gets wrong.
                Size preferred = presetText.GetPreferredSize(Size.Empty);
                int overlayWidth = Math.Min(maximumWidth, Math.Max(56, preferred.Width + 10));
                int overlayHeight = Math.Min(clientHeight, Math.Max(22, preferred.Height + 6));
                const int toolbarBandHeight = 48;
                int centerX = hasUserOffset
                    ? origin.X + userOffset.X
                    : origin.X + (int)(clientWidth * 0.445);
                int centerY = hasUserOffset
                    ? origin.Y + userOffset.Y
                    : origin.Y + toolbarBandHeight / 2;
                int left = centerX - overlayWidth / 2;
                int top = centerY - overlayHeight / 2;
                left = Math.Max(origin.X, Math.Min(left, origin.X + clientWidth - overlayWidth));
                top = Math.Max(origin.Y, Math.Min(top, origin.Y + clientHeight - overlayHeight));
                var newPosition = new Rectangle(left, top, overlayWidth, overlayHeight);

                if (!dragging && newPosition != lastPosition)
                {
                    SetWindowPos(Handle, new IntPtr(-1), newPosition.X, newPosition.Y,
                        newPosition.Width, newPosition.Height, 0x0010 | 0x0040);
                    lastPosition = newPosition;
                }
                if (!Visible) Show();
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NativeRect
            {
                public int Left;
                public int Top;
                public int Right;
                public int Bottom;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NativePoint
            {
                public int X;
                public int Y;
            }

            [DllImport("user32.dll")]
            private static extern IntPtr GetForegroundWindow();

            [DllImport("user32.dll")]
            private static extern IntPtr GetAncestor(IntPtr windowHandle, uint flags);

            [DllImport("user32.dll")]
            private static extern bool IsWindow(IntPtr windowHandle);

            [DllImport("user32.dll")]
            private static extern bool IsWindowVisible(IntPtr windowHandle);

            [DllImport("user32.dll")]
            private static extern bool IsIconic(IntPtr windowHandle);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool GetClientRect(IntPtr windowHandle, out NativeRect rect);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool ClientToScreen(IntPtr windowHandle, ref NativePoint point);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool SetWindowPos(IntPtr windowHandle, IntPtr insertAfter,
                int x, int y, int width, int height, uint flags);
        }


        private int LoadOverlayFontSize()
        {
            try
            {
                string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), "EqualiserPanel.overlayfont");
                int value;
                if (int.TryParse(SettingsStore.ReadAllText(path), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                    && value >= MinimumOverlayFontSize && value <= MaximumOverlayFontSize)
                    return value;
            }
            catch { }

            return DefaultOverlayFontSize;
        }

        private int LoadPanelHeight()
        {
            try
            {
                string path = Path.Combine(mbApiInterface.Setting_GetPersistentStoragePath(), "EqualiserPanel.height");
                int value;
                if (int.TryParse(SettingsStore.ReadAllText(path), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                    && value >= MinimumPanelHeightPixels && value <= MaximumPanelHeightPixels)
                    return value;
            }
            catch { }

            return DefaultPanelHeightPixels;
        }

        private volatile int shownSlot = -1;   // the preset line whose name the box is showing (-1 = none)

        private string FindPresetText()
        {
            shownSlot = -1;
            string activePreset = ReadMusicBeePresetName();
            string activeTrim = string.IsNullOrWhiteSpace(activePreset) ? null : activePreset.Trim();

            bool IsConfiguredLabelMatch(string configuredLabel, string candidate)
            {
                if (string.IsNullOrWhiteSpace(configuredLabel) || string.IsNullOrWhiteSpace(candidate))
                    return false;

                string configured = configuredLabel.Trim();
                string name = candidate.Trim();
                if (string.Equals(name, configured, StringComparison.OrdinalIgnoreCase))
                    return true;

                if (!name.StartsWith(configured, StringComparison.OrdinalIgnoreCase))
                    return false;

                int suffixIndex = configured.Length;
                if (suffixIndex == name.Length)
                    return true;

                char next = name[suffixIndex];
                return next == '-' || next == '_' || next == ' ' || next == '(' || next == '[' || next == '{';
            }

            if (currentEqSlot >= 0 && currentEqSlot < EqSlotCount)
            {
                string pluginPreset = GetEqSlotName(currentEqSlot);
                if (!string.IsNullOrWhiteSpace(pluginPreset) &&
                    (string.IsNullOrWhiteSpace(activeTrim) ||
                     IsConfiguredLabelMatch(pluginPreset, activeTrim)))
                {
                    shownSlot = currentEqSlot;
                    return pluginPreset;
                }
            }

            for (int i = 0; i < EqSlotCount; i++)
            {
                string pluginPreset = GetEqSlotName(i);
                if (string.IsNullOrWhiteSpace(pluginPreset)) continue;

                if (string.IsNullOrWhiteSpace(activeTrim) ||
                    IsConfiguredLabelMatch(pluginPreset, activeTrim))
                {
                    shownSlot = i;
                    return pluginPreset;
                }
            }

            if (!string.IsNullOrWhiteSpace(activeTrim)) return activeTrim;

            foreach (Form f in Application.OpenForms)
            {
                if (f.IsDisposed) continue;
                Control presetControl = FindControlByName(f, "equaliserName");
                if (presetControl != null && !string.IsNullOrWhiteSpace(presetControl.Text))
                    return presetControl.Text.Trim();
            }
            return null;
        }

        private string ReadMusicBeePresetName()
        {
            try
            {
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type holderType = assembly.GetType(MusicBeePresetHolderType, false);
                    if (holderType == null) continue;

                    FieldInfo presetField = holderType.GetField(
                        MusicBeePresetHolderField, BindingFlags.Public | BindingFlags.Static);
                    return presetField?.GetValue(null) as string;
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        private Control FindControlByName(Control root, string name)
        {
            foreach (Control c in root.Controls)
            {
                if (c == null || c.IsDisposed) continue;

                if (string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
                    return c;

                Control found = FindControlByName(c, name);
                if (found != null) return found;
            }

            return null;
        }


        private const int EqSlotCount = 20;
        private const string SlotsFileName = "EqualiserPanel.slots";
        private const string VerifiedMusicBeeVersion = "3.7.9744.34077";

        private sealed class EqSlot
        {
            public string Label = "";
            public string FilePath = "";
            public bool IncludeInRotation = true;
            public string IconPath = "";
        }

        private readonly EqSlot[] eqSlots = CreateEqSlots();
        private int currentEqSlot = -1;
        private ToolTip settingsTip;
        private volatile bool eqReapplyPending;
        private int eqReapplyAttempts;
        private IntPtr musicBeeMainWindow;

        private static EqSlot[] CreateEqSlots()
        {
            var slots = new EqSlot[EqSlotCount];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = new EqSlot();
            return slots;
        }

        // ---- persistence ---------------------------------------------------------------------------------

        private void LoadEqSlots()
        {
            try
            {
                string dir = !string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath();
                string path = Path.Combine(dir, SlotsFileName);
                if (!SettingsStore.Exists(path)) return;

                string[] lines = SettingsStore.ReadAllLines(path);
                int slotLines = lines.Length;
                int last = -1;
                bool hasLast = lines.Length > 0 && lines[lines.Length - 1].IndexOf('\t') < 0 &&
                    int.TryParse(lines[lines.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out last);
                if (hasLast) slotLines = lines.Length - 1;

                for (int i = 0; i < EqSlotCount && i < slotLines; i++)
                {
                    string[] fields = lines[i].Split('\t');
                    if (fields.Length < 2) continue;
                    eqSlots[i].Label = fields[0];
                    eqSlots[i].FilePath = fields[1];
                    bool includeInRotation;
                    if (fields.Length > 2 && bool.TryParse(fields[2], out includeInRotation))
                        eqSlots[i].IncludeInRotation = includeInRotation;
                    if (fields.Length > 3) eqSlots[i].IconPath = fields[3];
                }

                if (hasLast &&
                    last >= 0 && last < EqSlotCount && !string.IsNullOrEmpty(eqSlots[last].FilePath))
                {
                    currentEqSlot = last;
                    eqReapplyPending = true;   // MusicBee restarts with our preset name but can't find a file for it
                }
            }
            catch (Exception ex) { Trace("Loading EQ slots failed: " + ex.Message); }
        }

        private void SaveEqSlots()
        {
            try
            {
                var lines = new string[EqSlotCount + 1];
                for (int i = 0; i < EqSlotCount; i++)
                {
                    string label = (eqSlots[i].Label ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
                    string icon = (eqSlots[i].IconPath ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
                    lines[i] = label + "\t" + (eqSlots[i].FilePath ?? "") + "\t" +
                        eqSlots[i].IncludeInRotation.ToString(CultureInfo.InvariantCulture) + "\t" + icon;
                }
                lines[EqSlotCount] = currentEqSlot.ToString(CultureInfo.InvariantCulture);

                string dir = !string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath();
                SettingsStore.WriteAllLines(Path.Combine(dir, SlotsFileName), lines);
            }
            catch (Exception ex) { Trace("Saving EQ slots failed: " + ex.Message); }
        }

        // ---- .sde parsing --------------------------------------------------------------------------------

        // Same format MusicBee reads: "[Equalizer]", "LeftPreamp=<dB>", "Left1=<dB>" .. "Left15=<dB>".
        // The Right* lines are ignored, as MusicBee ignores them too.
        private static bool TryReadSde(string path, out float preampDb, out float[] gains, out string error)
        {
            preampDb = 0f;
            gains = null;
            error = null;
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    error = "file not found: " + path;
                    return false;
                }

                string[] lines = File.ReadAllLines(path);
                if (lines.Length == 0 ||
                    !string.Equals(lines[0].Trim(), "[Equalizer]", StringComparison.OrdinalIgnoreCase))
                {
                    error = "missing [Equalizer] header: " + path;
                    return false;
                }

                var values = new float[15];
                int highestBand = 0;
                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = line.Substring(0, eq).Trim();
                    string text = line.Substring(eq + 1).Trim().Replace(',', '.');
                    float value;
                    if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                        float.IsNaN(value) || float.IsInfinity(value))
                        continue;

                    if (string.Equals(key, "LeftPreamp", StringComparison.OrdinalIgnoreCase))
                    {
                        preampDb = Math.Max(-30f, Math.Min(30f, value));
                        continue;
                    }

                    int band;
                    if (key.Length > 4 && key.StartsWith("Left", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(key.Substring(4), NumberStyles.None, CultureInfo.InvariantCulture, out band) &&
                        band >= 1 && band <= 15)
                    {
                        values[band - 1] = Math.Max(-15f, Math.Min(15f, value));   // DX8 parametric EQ range
                        if (band > highestBand) highestBand = band;
                    }
                }

                if (highestBand == 0)
                {
                    error = "no Left<band>= lines: " + path;
                    return false;
                }

                gains = new float[highestBand > 10 ? 15 : 10];
                Array.Copy(values, gains, gains.Length);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // ---- cycling -------------------------------------------------------------------------------------

        // Called on right-click from the overlay's UI thread.
        // direction: +1 next preset, -1 previous preset.
        private void CycleEqualiserPreset(int direction)
        {
            ThreadPool.QueueUserWorkItem(_ => CycleLinkedPresetCore(direction));
        }

        private void CycleLinkedPresetCore(int direction)
        {
            try
            {
                int next = FindNextEqSlot(direction);
                if (next < 0)
                {
                    Trace("Right-click: no EQ presets linked in the plugin settings");
                    ShowOverlayNotice("SET EQ FILES", 2000);
                    return;
                }

                RunOnMusicBeeThread(() => ApplyEqSlot(next, true));
            }
            catch (Exception ex)
            {
                Trace("Preset cycling failed: " + ex);
                ShowOverlayNotice("EQ ERROR", 2500);
            }
        }

        private int FindNextEqSlot(int direction)
        {
            int start = currentEqSlot;
            if (start < 0) start = direction > 0 ? -1 : 0;   // nothing applied yet: forward lands on the first slot, backward on the last
            for (int step = 1; step <= EqSlotCount; step++)
            {
                int index = (((start + direction * step) % EqSlotCount) + EqSlotCount) % EqSlotCount;
                if (eqSlots[index].IncludeInRotation && !string.IsNullOrEmpty(eqSlots[index].FilePath))
                    return index;
            }

            return -1;
        }

        private string GetEqSlotName(int slot)
        {
            EqSlot s = eqSlots[slot];
            string name = (s.Label ?? "").Trim();
            if (name.Length == 0 && !string.IsNullOrEmpty(s.FilePath))
                name = Path.GetFileNameWithoutExtension(s.FilePath);

            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            name = name.Trim();

            // "Manual" and "Auto-Select by Genre" are special names inside MusicBee.
            if (name.Length == 0 ||
                name.Equals("Manual", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("Auto-Select by Genre", StringComparison.OrdinalIgnoreCase))
                name = (name + " (EQ " + (slot + 1) + ")").Trim();

            return name;
        }

        // Must run on MusicBee's UI thread (see RunOnMusicBeeThread).
        private bool ApplyEqSlot(int slot, bool enableEqualiser)
        {
            try
            {
                EqSlot s = eqSlots[slot];
                string name = GetEqSlotName(slot);
                float preampDb;
                float[] gains;
                string error;
                if (!TryReadSde(s.FilePath, out preampDb, out gains, out error))
                {
                    Trace("EQ slot " + (slot + 1) + ": " + error);
                    ShowOverlayNotice("EQ FILE ERROR", 2500);
                    return false;
                }

                if (enableEqualiser)
                {
                    try
                    {
                        if (!mbApiInterface.Player_GetEqualiserEnabled())
                            mbApiInterface.Player_SetEqualiserEnabled(true);
                    }
                    catch (Exception ex) { Trace("Could not enable the equaliser: " + ex.Message); }
                }

                if (!MusicBeeEq.TryApply(name, preampDb, gains, out error))
                {
                    Trace("EQ slot " + (slot + 1) + ": apply failed: " + error);
                    ShowOverlayNotice("EQ API CHANGED", 3000);
                    return false;
                }

                currentEqSlot = slot;
                SaveEqSlots();
                Trace("Applied EQ slot " + (slot + 1) + " '" + name + "' (" + gains.Length + " bands, preamp " +
                    preampDb.ToString("0.0", CultureInfo.InvariantCulture) + " dB)");
                RefreshOverlayNow();
                return true;
            }
            catch (Exception ex)
            {
                Trace("Applying EQ slot failed: " + ex);
                ShowOverlayNotice("EQ ERROR", 2500);
                return false;
            }
        }

        private void RunOnMusicBeeThread(Action work)
        {
            Control main = null;
            try
            {
                if (musicBeeMainWindow != IntPtr.Zero)
                    main = Control.FromHandle(musicBeeMainWindow);
            }
            catch { }

            if (main != null && !main.IsDisposed && main.IsHandleCreated)
            {
                try
                {
                    main.BeginInvoke(work);
                    return;
                }
                catch (Exception ex) { Trace("Dispatch to MusicBee's UI thread failed: " + ex.Message); }
            }

            work();
        }

        // After a MusicBee restart it still remembers our preset's name but has no file for it and falls back to
        // a flat curve, so put the last linked preset back once the player is up.
        private void HandleEqNotification(NotificationType type)
        {
            if (!eqReapplyPending) return;
            if (type != NotificationType.PluginStartup &&
                type != NotificationType.TrackChanged &&
                type != NotificationType.PlayStateChanged)
                return;

            RunOnMusicBeeThread(TryReapplyLastEqSlot);
        }

        private void TryReapplyLastEqSlot()
        {
            if (!eqReapplyPending) return;

            int slot = currentEqSlot;
            if (slot < 0 || string.IsNullOrEmpty(eqSlots[slot].FilePath))
            {
                eqReapplyPending = false;
                return;
            }

            string active = ReadMusicBeePresetName();
            if (string.IsNullOrWhiteSpace(active))
            {
                if (++eqReapplyAttempts >= 5) eqReapplyPending = false;
                return;
            }

            // The user picked something else in MusicBee since: leave their choice alone.
            if (!string.Equals(active.Trim(), GetEqSlotName(slot), StringComparison.OrdinalIgnoreCase))
            {
                eqReapplyPending = false;
                return;
            }

            if (ApplyEqSlot(slot, false) || ++eqReapplyAttempts >= 5)
                eqReapplyPending = false;
        }

        // ---- settings page -------------------------------------------------------------------------------

        private int visibleSlotCount;

        // One line per preset slot. Only the used slots are shown (at least one); "+" adds another line.
        private void BuildSlotRows(Card card)
        {
            if (settingsTip != null) settingsTip.Dispose();
            settingsTip = new ToolTip();

            int used = 0;
            for (int i = 0; i < EqSlotCount; i++)
                if (!string.IsNullOrEmpty(eqSlots[i].FilePath) || !string.IsNullOrEmpty(eqSlots[i].Label)) used = i + 1;
            visibleSlotCount = Math.Max(1, used);

            var grid = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 6,
                BackColor = Ui.CardBack, Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Ui.AddFull(card, grid);

            Button add = Ui.MakeButton("+");
            add.MinimumSize = new Size(Ui.S(44), Ui.S(32));
            add.Anchor = AnchorStyles.Left;
            int addRow = card.NextRow++;
            card.Rows.Controls.Add(add, 0, addRow);

            Action<int> addLine = index =>
            {
                var labelBox = Ui.MakeTextBox();
                labelBox.Text = eqSlots[index].Label;

                var pathBox = Ui.MakeTextBox();
                pathBox.ReadOnly = true;
                pathBox.Text = Path.GetFileName(eqSlots[index].FilePath ?? "");
                settingsTip.SetToolTip(pathBox, eqSlots[index].FilePath);   // full path on hover

                Button browse = Ui.MakeButton("Browse...");
                Button clear = Ui.MakeButton("Clear");
                FlowLayoutPanel iconPicker = Ui.MakeIconPicker(() => eqSlots[index].IconPath, p =>
                {
                    eqSlots[index].IconPath = p;
                    SaveEqSlots();
                    RefreshOverlayNow();
                });
                var includeInRotation = new CheckBox
                {
                    Text = "Cycle", AutoSize = true, Checked = eqSlots[index].IncludeInRotation, Font = Ui.Normal,
                    ForeColor = Ui.TextColour, BackColor = Ui.CardBack, Anchor = AnchorStyles.Left, Margin = new Padding(Ui.S(6), 0, 0, 0)
                };

                includeInRotation.CheckedChanged += (s, e) =>
                {
                    eqSlots[index].IncludeInRotation = includeInRotation.Checked;
                    SaveEqSlots();
                };

                labelBox.TextChanged += (s, e) =>
                {
                    eqSlots[index].Label = labelBox.Text;
                    SaveSettings();
                };

                browse.Click += (s, e) =>
                {
                    using (var dialog = new OpenFileDialog())
                    {
                        dialog.Title = "Choose equaliser preset " + (index + 1);
                        dialog.Filter = "Equaliser preset (*.sde)|*.sde|All files (*.*)|*.*";
                        try
                        {
                            if (!string.IsNullOrEmpty(eqSlots[index].FilePath))
                                dialog.InitialDirectory = Path.GetDirectoryName(eqSlots[index].FilePath);
                        }
                        catch { }

                        if (dialog.ShowDialog(card.FindForm()) != DialogResult.OK) return;

                        float preampDb;
                        float[] gains;
                        string error;
                        if (!TryReadSde(dialog.FileName, out preampDb, out gains, out error))
                        {
                            MessageBox.Show(card.FindForm(), "That doesn't look like an equaliser preset:\n" + error,
                                "Equaliser Panel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        eqSlots[index].FilePath = dialog.FileName;
                        pathBox.Text = Path.GetFileName(dialog.FileName);
                        settingsTip.SetToolTip(pathBox, dialog.FileName);
                        if (string.IsNullOrWhiteSpace(labelBox.Text))
                            labelBox.Text = Path.GetFileNameWithoutExtension(dialog.FileName);   // saves via TextChanged
                        SaveSettings();
                    }
                };

                clear.Click += (s, e) =>
                {
                    eqSlots[index].FilePath = "";
                    eqSlots[index].Label = "";
                    eqSlots[index].IncludeInRotation = true;
                    eqSlots[index].IconPath = "";
                    ((Action)iconPicker.Tag)();
                    pathBox.Text = "";
                    settingsTip.SetToolTip(pathBox, "");
                    labelBox.Text = "";
                    includeInRotation.Checked = true;
                    if (currentEqSlot == index) currentEqSlot = -1;
                    SaveSettings();
                };

                grid.Controls.Add(labelBox, 0, index);
                grid.Controls.Add(pathBox, 1, index);
                grid.Controls.Add(browse, 2, index);
                grid.Controls.Add(clear, 3, index);
                grid.Controls.Add(includeInRotation, 4, index);
                grid.Controls.Add(iconPicker, 5, index);
            };

            for (int i = 0; i < visibleSlotCount; i++) addLine(i);
            add.Visible = visibleSlotCount < EqSlotCount;
            add.Click += (s, e) =>
            {
                if (visibleSlotCount >= EqSlotCount) return;
                addLine(visibleSlotCount);
                visibleSlotCount++;
                add.Visible = visibleSlotCount < EqSlotCount;
            };
        }

        // ---- bridge into MusicBee's own equaliser --------------------------------------------------------

        private static class MusicBeeEq
        {
            // Obfuscated names from MusicBee.exe 3.7.9744.34077.
            private const string PresetTypeName = "#=z0vA6iBXBXKj3uwq586ikiAH8TmGUmbwkbQ==";        // name, preamp, gains[]
            private const string StoreTypeName = "#=zi8C7$o$YcDrSsOhuIUEiN7lJAzKmUm2JRQ==";         // loads/saves .sde files
            private const string StoreCacheField = "#=z2YW8Mh8=";                                    // static Dictionary<string, preset>
            private const string EngineTypeName = "#=zQbgpn8o1iIy08e6Sw2f7BJg=";                    // audio engine
            private const string ApplyMethodName = "#=zdlMiO6fWQ6keCckVtA==";                       // static void (preset, bool)

            private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Static |
                BindingFlags.Public | BindingFlags.NonPublic;

            private static readonly object sync = new object();
            private static ConstructorInfo presetConstructor;
            private static IDictionary presetCache;
            private static MethodInfo applyMethod;

            // Builds a preset from the file's values, registers it under its name (MusicBee re-loads presets by
            // name while applying them), then hands it to the same routine its own preset list uses.
            public static bool TryApply(string name, float preampDb, float[] gains, out string error)
            {
                lock (sync)
                {
                    if (!EnsureReady(out error)) return false;

                    try
                    {
                        float preampLinear = (float)Math.Pow(10.0, preampDb / 20.0);   // MusicBee stores dB in files, linear in memory
                        object preset = presetConstructor.Invoke(new object[] { name, preampLinear, gains });
                        presetCache[name] = preset;
                        applyMethod.Invoke(null, new object[] { preset, true });
                        error = null;
                        return true;
                    }
                    catch (TargetInvocationException ex)
                    {
                        error = (ex.InnerException ?? ex).ToString();
                        return false;
                    }
                    catch (Exception ex)
                    {
                        error = ex.ToString();
                        return false;
                    }
                }
            }

            private static bool EnsureReady(out string error)
            {
                error = null;
                if (presetConstructor != null && presetCache != null && applyMethod != null) return true;

                try
                {
                    Assembly assembly = FindMusicBeeAssembly();
                    string version = assembly == null ? "?" : assembly.GetName().Version.ToString();
                    string prefix = "MusicBee " + version + " (plugin built against " + VerifiedMusicBeeVersion + "): ";
                    if (assembly == null)
                    {
                        error = prefix + "main assembly not found";
                        return false;
                    }

                    Type presetType = FindType(assembly, PresetTypeName);
                    Type storeType = FindType(assembly, StoreTypeName);
                    Type engineType = FindType(assembly, EngineTypeName);
                    if (presetType == null || storeType == null || engineType == null)
                    {
                        error = prefix + "internal types not found (preset=" + (presetType != null) +
                            ", store=" + (storeType != null) + ", engine=" + (engineType != null) + ")";
                        return false;
                    }

                    ConstructorInfo constructor = presetType.GetConstructor(AnyMember, null,
                        new Type[] { typeof(string), typeof(float), typeof(float[]) }, null);
                    if (constructor == null)
                    {
                        error = prefix + "preset constructor not found";
                        return false;
                    }

                    RuntimeHelpers.RunClassConstructor(storeType.TypeHandle);
                    FieldInfo cacheField = storeType.GetField(StoreCacheField, AnyMember);
                    IDictionary cache = cacheField == null ? null : cacheField.GetValue(null) as IDictionary;
                    if (cache == null)
                    {
                        error = prefix + "preset cache not found";
                        return false;
                    }

                    MethodInfo apply = engineType.GetMethod(ApplyMethodName, AnyMember, null,
                        new Type[] { presetType, typeof(bool) }, null);
                    if (apply == null || !apply.IsStatic)
                    {
                        error = prefix + "apply routine not found";
                        return false;
                    }

                    presetConstructor = constructor;
                    presetCache = cache;
                    applyMethod = apply;
                    return true;
                }
                catch (Exception ex)
                {
                    error = "Setting up the MusicBee bridge failed: " + ex;
                    return false;
                }
            }

            private static Assembly FindMusicBeeAssembly()
            {
                Assembly entry = Assembly.GetEntryAssembly();
                if (entry != null && FindType(entry, PresetTypeName) != null)
                    return entry;

                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (assembly.IsDynamic) continue;
                    if (FindType(assembly, PresetTypeName) != null)
                        return assembly;
                }

                return null;
            }

            private static Type FindType(Assembly assembly, string name)
            {
                Type[] types;
                try { types = assembly.GetTypes(); }
                catch (ReflectionTypeLoadException ex) { types = ex.Types; }
                catch { return null; }

                if (types == null) return null;
                foreach (Type type in types)
                {
                    if (type != null && type.Name == name)
                        return type;
                }

                return null;
            }
        }
    }

    // ===== LoudnessModule.cs ===========================================
    // Loudness / tone presets for MusicBee, by EQ-preset pairing.
    //
    // A small borderless box on the toolbar (same window style as the Output Device overlay) with six segments:
    //     OFF | ON | (Omega) | Bass | Mid | Tre
    // Every EQ preset can have a partner preset for each of ON, Omega, Bass, Mid and Tre. Clicking a segment switches
    // from the current preset to its partner for that segment; OFF goes back to the preset you started from.
    // If you change preset yourself while a segment is active, the new preset's partner is applied (or the box
    // switches itself off if the new preset has none).
    //
    // Partners are chosen in MusicBee > Preferences > Plugins > this plugin. If a preset has no explicit partner,
    // a preset named "<name> Loudness" (ON), "<name> Omega" (also "<name> Pioneer"), "<name> Bass", "<name> Mid" or
    // "<name> Tre" (also "<name> Treble") is used when it exists. "Omega" here is the Greek capital letter.
    //
    // Legacy files from MusicBee's persistent storage folder:
    //     Loudness.position   x,y of the box, relative to MusicBee's window (saved after every drag)
    //     Loudness.fontsize   text size of the box in points (saved when changed in the settings page)
    //     Loudness.pairs      one line per preset: name TAB on TAB omega TAB bass TAB mid TAB tre
    // The selected segment itself is not saved: MusicBee always starts with the box on OFF.
    //
    // MusicBee's plugin API cannot load EQ presets, so this calls two of MusicBee's own (obfuscated) internal
    // methods by reflection. The names below are for MusicBee 3.7.9744.34077 and WILL CHANGE in other builds.
    // If they can't be found, the box says "UNSUPPORTED MUSICBEE" and does nothing (nothing breaks).
    //
    // Build: PlayerBarInMainPlayer.csproj; legacy files are consolidated into this plugin.
    internal sealed class LoudnessModule
    {
        private MusicBeeApiInterface mbApiInterface;
        private Point? savedOverlayOffset;
        private string storagePath;
        private IntPtr musicBeeMainWindow;

        private const string PositionFileName = "Loudness.position";
        private const string PairsFileName = "Loudness.pairs";
        private const string FontFileName = "Loudness.fontsize";
        private const string ButtonsFileName = "Loudness.buttons";

        // 0 = OFF, 1 = ON, 2 = Omega, 3 = Bass, 4 = Mid, 5 = Tre
        private const int ModeCount = 6;
        private static readonly string[] ModeLabels = { "OFF", "ON", "Ω", "BASS", "MID", "TRE" };
        private static readonly string[] ModeTitles =
            { "", "Loudness ON uses", "Ω uses", "Bass uses", "Mid uses", "Tre uses" };
        // Automatic naming rule per mode: "<preset name>" + suffix
        private static readonly string[][] ModeSuffixes =
        {
            null,
            new[] { " Loudness" },
            new[] { " Ω", " Omega", " Pioneer" },
            new[] { " Bass" },
            new[] { " Mid" },
            new[] { " Tre", " Treble" }
        };

        private const int AllButtonsMask = 0x0F;      // bits 0..3 = modes 2..5 (Omega, Bass, Mid, Tre)

        private const int DefaultFontSize = 9;
        private const int MinFontSize = 6;
        private const int MaxFontSize = 24;
        private volatile int overlayFontSize = DefaultFontSize;
        private volatile int visibleButtonMask = AllButtonsMask;

        private readonly EqBridge bridge = new EqBridge();

        private volatile int currentMode = 0;     // what the box shows
        private int appliedMode = 0;              // what is really applied (MusicBee's UI thread only)
        private volatile bool loudnessActive = false;
        private volatile string activeName;       // the partner preset we switched to
        private string baseName;                  // the preset the user started from
        private bool eqWasEnabled;
        private int externalCheckRunning;

        // base preset -> partners for modes 1..5; copy-on-write, never modified once published
        private volatile Dictionary<string, string[]> pairs = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        private readonly object pairsLock = new object();
        private volatile string[] knownPresets = new string[0];

        public void Init(MusicBeeApiInterface api)
        {
            Log("Initialise entered");
            try { AppDomain.CurrentDomain.FirstChanceException += OnFirstChance; } catch { }
            try
            {
                InitialiseCore(api);
                Log("Init returned OK");
            }
            catch (Exception ex)
            {
                LogFatal("Initialise", ex);
                throw;
            }
        }

        // Step-by-step trace kept with PlayerBarInMainPlayer's plugin data.
        private static void Log(string message)
        {
            PluginLog.Message("Loudness: " + message);
        }

        // Records where any NullReferenceException is thrown anywhere in MusicBee (including MusicBee's own code),
        // so a failure that happens after Initialise returns can be located. Capped to keep the log short.
        private static int firstChanceLogged;

        private static void OnFirstChance(object sender, FirstChanceExceptionEventArgs e)
        {
            try
            {
                if (!(e.Exception is NullReferenceException)) return;
                if (Interlocked.Increment(ref firstChanceLogged) > 12) return;
                Log("NullReferenceException thrown. Stack:" + Environment.NewLine + new StackTrace(1, false));
            }
            catch { }
        }

        // Writes the full exception (with stack trace) alongside the plugin's other logs.
        private static void LogFatal(string where, Exception ex)
        {
            PluginLog.Error("Loudness " + where, ex);
        }

        private void InitialiseCore(MusicBeeApiInterface api)
        {
            mbApiInterface = api;
            Log("API initialised");
            try { storagePath = mbApiInterface.Setting_GetPersistentStoragePath(); } catch { }
            try { musicBeeMainWindow = mbApiInterface.MB_GetWindowHandle(); } catch { }
            try { savedOverlayOffset = LoadOverlayOffset(); } catch (Exception ex) { LogFatal("LoadOverlayOffset", ex); }
            try { overlayFontSize = LoadFontSize(); } catch (Exception ex) { LogFatal("LoadFontSize", ex); }
            try { visibleButtonMask = LoadVisibleButtonMask(); } catch (Exception ex) { LogFatal("LoadVisibleButtonMask", ex); }
            try { LoadPairs(); } catch (Exception ex) { LogFatal("LoadPairs", ex); }

            try
            {
                bridge.Resolve();
                if (!bridge.Ready) Trace("Cannot find MusicBee's equaliser internals: " + bridge.Error);
            }
            catch (Exception ex) { LogFatal("Resolve", ex); }
            try { RefreshKnownPresets(); } catch (Exception ex) { LogFatal("RefreshKnownPresets", ex); }
            Log("Lookup ready=" + bridge.Ready + (bridge.Ready ? "" : " (" + bridge.Error + ")") +
                "; presets found=" + knownPresets.Length + "; pairs=" + pairs.Count +
                "; text size=" + overlayFontSize + "; position saved=" + savedOverlayOffset.HasValue);

            if (!bridge.Ready)
                Trace("Cannot find MusicBee's equaliser internals: " + bridge.Error);
        }

        // MusicBee calls this when the preferences are closed. The size is also saved the moment it is changed.
        public void SaveSettings()
        {
            try
            {
                SaveFontSize();
            }
            catch (Exception ex) { Trace("SaveSettings failed: " + ex.Message); }
        }

        public void Close(PluginCloseReason reason)
        {
            Log("Close: " + reason);
            try { AppDomain.CurrentDomain.FirstChanceException -= OnFirstChance; } catch { }
            // Close runs on MusicBee's thread: leave the user on the preset they started from.
            try { if (loudnessActive) ApplyMode(0); } catch { }
        }

        public void Uninstall() { }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            if (type == NotificationType.TrackChanged || type == NotificationType.PlayerEqualiserOnOffChanged)
                PollExternalChange();
        }

        internal int CurrentMode { get { return currentMode; } }

        internal void SelectMode(int mode)
        {
            SetMode(mode);
        }

        internal void ToggleEnabled()
        {
            SetMode(currentMode == 0 ? 1 : 0);
        }

        internal void CycleMode(int direction)
        {
            int current = Math.Max(0, Math.Min(ModeCount - 1, currentMode));
            int next = (current + (direction >= 0 ? 1 : ModeCount - 1)) % ModeCount;
            SetMode(next);
        }

        private void Trace(string message)
        {
            PluginLog.Message("Loudness: " + message);
        }

        // ---- Switching (must run on MusicBee's UI thread) -------------------------------------------------

        private void SetMode(int mode)
        {
            if (mode < 0 || mode >= ModeCount) return;
            Log("click: " + ModeLabels[mode] + " (bridge ready=" + bridge.Ready + ", current preset='" + bridge.CurrentName() + "')");
            currentMode = mode;   // the box shows the choice immediately
            RunOnMusicBeeThread(() =>
            {
                try
                {
                    if (!ApplyMode(mode)) currentMode = appliedMode;   // refused: show what is really active
                }
                catch (Exception ex)
                {
                    Trace("ApplyMode failed: " + ex.Message);
                    currentMode = appliedMode;
                    ShowOverlayNotice("PRESET ERROR", 2500);
                }
            });
        }

        private bool ApplyMode(int mode)
        {
            if (!bridge.Ready)
            {
                ShowOverlayNotice("UNSUPPORTED MUSICBEE", 3000);
                return false;
            }

            if (mode == 0)
            {
                if (loudnessActive)
                {
                    bridge.SwitchTo(baseName, true);
                    try { mbApiInterface.Player_SetEqualiserEnabled(eqWasEnabled); } catch { }
                }
                loudnessActive = false;
                activeName = null;
                appliedMode = 0;
                currentMode = 0;
                return true;
            }

            string start = loudnessActive ? baseName : bridge.CurrentName();
            string partner = FindPartner(start, mode);
            if (partner == null)
            {
                Log("no partner for '" + start + "' in mode " + ModeLabels[mode]);
                ShowOverlayNotice("NO PAIR " + ModeLabels[mode] + ": " + (string.IsNullOrEmpty(start) ? "?" : start), 3000);
                return false;
            }

            if (!loudnessActive)
            {
                try { eqWasEnabled = mbApiInterface.Player_GetEqualiserEnabled(); } catch { eqWasEnabled = true; }
                baseName = start;
            }

            try { mbApiInterface.Player_SetEqualiserEnabled(true); } catch { }
            if (!bridge.SwitchTo(partner, true))
            {
                Log("switch to '" + partner + "' failed");
                ShowOverlayNotice("NOT FOUND: " + partner, 3000);
                if (!loudnessActive) { try { mbApiInterface.Player_SetEqualiserEnabled(eqWasEnabled); } catch { } }
                return false;
            }

            loudnessActive = true;
            activeName = partner;
            appliedMode = mode;
            currentMode = mode;
            return true;
        }

        // Polled from the overlay thread. If the preset was changed by someone else while a segment is active,
        // re-pair on MusicBee's thread.
        private void PollExternalChange()
        {
            if (!loudnessActive || !bridge.Ready) return;
            string now = bridge.CurrentName();
            string expected = activeName;
            if (expected == null || string.Equals(now, expected, StringComparison.OrdinalIgnoreCase)) return;
            if (Interlocked.CompareExchange(ref externalCheckRunning, 1, 0) != 0) return;

            RunOnMusicBeeThread(() =>
            {
                try
                {
                    if (!loudnessActive) return;
                    string cur = bridge.CurrentName();
                    if (string.Equals(cur, activeName, StringComparison.OrdinalIgnoreCase)) return;

                    string partner = FindPartner(cur, appliedMode);
                    if (partner != null && bridge.SwitchTo(partner, true))
                    {
                        baseName = cur;
                        activeName = partner;
                    }
                    else
                    {
                        // New preset has no pair: leave the user's choice alone and switch the box off.
                        loudnessActive = false;
                        activeName = null;
                        appliedMode = 0;
                        currentMode = 0;
                        ShowOverlayNotice("NO PAIR: " + cur, 3000);
                    }
                }
                catch (Exception ex) { Trace("External change handling failed: " + ex.Message); }
                finally
                {
                    Interlocked.Exchange(ref externalCheckRunning, 0);
                }
            });
        }

        // ---- Pairs ---------------------------------------------------------------------------------------

        private string FindPartner(string presetName, int mode)
        {
            if (string.IsNullOrEmpty(presetName) || mode < 1 || mode >= ModeCount) return null;

            string[] entry;
            if (pairs.TryGetValue(presetName, out entry) && mode - 1 < entry.Length)
            {
                // an explicit entry: an empty value means "(none)" and is respected
                string value = entry[mode - 1];
                return string.IsNullOrEmpty(value) ? null : value;
            }
            // no entry yet (or an older file without this column): use the naming rule
            return ConventionPartner(presetName, mode);
        }

        private string ConventionPartner(string presetName, int mode)
        {
            if (mode < 1 || mode >= ModeCount) return null;
            foreach (string suffix in ModeSuffixes[mode])
            {
                string wanted = presetName + suffix;
                foreach (string name in knownPresets)
                    if (string.Equals(name, wanted, StringComparison.OrdinalIgnoreCase)) return name;
            }
            return null;
        }

        private void RefreshKnownPresets()
        {
            try { knownPresets = bridge.ListPresets(storagePath); }
            catch (Exception ex) { Trace("Listing presets failed: " + ex.Message); }
        }

        // ---- Saving and loading (legacy MusicBee persistent-storage paths) -------------------------------

        private string StorageFile(string fileName)
        {
            string dir = !string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath();
            return Path.Combine(dir, fileName);
        }

        // Writes to a temporary file first, then swaps it in, so a crash can never leave a half-written file.
        private static void WriteFileSafely(string path, string text)
        {
            SettingsStore.WriteAllText(path, text);   // all settings go into the one combined file
        }

        private void LoadPairs()
        {
            var loaded = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            try
            {
                string path = StorageFile(PairsFileName);
                if (SettingsStore.Exists(path))
                {
                    foreach (string line in SettingsStore.ReadAllLines(path, Encoding.UTF8))
                    {
                        string[] parts = line.Split('\t');
                        if (parts.Length < 2 || parts[0].Length == 0) continue;

                        // older files have only two partner columns (ON and the old third mode); extra columns are fine
                        var partners = new string[parts.Length - 1];
                        Array.Copy(parts, 1, partners, 0, partners.Length);
                        loaded[parts[0]] = partners;
                    }
                }
            }
            catch (Exception ex) { Trace("Loading pairs failed: " + ex.Message); }
            pairs = loaded;
        }

        private void UpdatePair(string presetName, string[] partners)
        {
            if (string.IsNullOrEmpty(presetName) || partners == null) return;
            lock (pairsLock)
            {
                var copy = new Dictionary<string, string[]>(pairs, StringComparer.OrdinalIgnoreCase);
                copy[presetName] = (string[])partners.Clone();
                pairs = copy;
                try
                {
                    var sb = new StringBuilder();
                    foreach (var pair in copy)
                    {
                        sb.Append(Clean(pair.Key));
                        for (int i = 0; i < ModeCount - 1; i++)
                            sb.Append('\t').Append(i < pair.Value.Length ? Clean(pair.Value[i]) : "");
                        sb.AppendLine();
                    }
                    WriteFileSafely(StorageFile(PairsFileName), sb.ToString());
                }
                catch (Exception ex) { Trace("Saving pairs failed: " + ex.Message); }
            }
        }

        private static string Clean(string s)
        {
            return (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }

        private static int ClampFontSize(int value)
        {
            return Math.Max(MinFontSize, Math.Min(MaxFontSize, value));
        }

        private int LoadFontSize()
        {
            try
            {
                string path = StorageFile(FontFileName);
                int value;
                if (SettingsStore.Exists(path) &&
                    int.TryParse(SettingsStore.ReadAllText(path).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) &&
                    value >= MinFontSize && value <= MaxFontSize)
                    return value;
            }
            catch { }
            return DefaultFontSize;
        }

        private void SaveFontSize()
        {
            try { WriteFileSafely(StorageFile(FontFileName), overlayFontSize.ToString(CultureInfo.InvariantCulture)); }
            catch (Exception ex) { Trace("Saving text size failed: " + ex.Message); }
        }

        private int LoadVisibleButtonMask()
        {
            try
            {
                string path = StorageFile(ButtonsFileName);
                int value;
                if (SettingsStore.Exists(path) &&
                    int.TryParse(SettingsStore.ReadAllText(path).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                {
                    return value & AllButtonsMask;
                }
            }
            catch { }
            return AllButtonsMask;
        }

        private void SetButtonVisible(int mode, bool visible)
        {
            if (mode < 2 || mode >= ModeCount) return;
            int bit = 1 << (mode - 2);
            int mask = visibleButtonMask;
            visibleButtonMask = visible ? mask | bit : mask & ~bit;
            try { WriteFileSafely(StorageFile(ButtonsFileName), visibleButtonMask.ToString(CultureInfo.InvariantCulture)); }
            catch (Exception ex) { Trace("Saving button visibility failed: " + ex.Message); }

            if (!visible && currentMode == mode) SetMode(0);
        }

        private static bool IsModeVisible(int mode, int mask)
        {
            return mode < 2 || mode >= ModeCount || (mask & (1 << (mode - 2))) != 0;
        }

        private Point? LoadOverlayOffset()
        {
            try
            {
                string path = StorageFile(PositionFileName);
                if (!SettingsStore.Exists(path)) return null;
                string[] values = SettingsStore.ReadAllText(path).Trim().Split(',');
                int x, y;
                if (values.Length == 2 &&
                    int.TryParse(values[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out x) &&
                    int.TryParse(values[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out y) &&
                    x >= 0 && y >= 0)
                    return new Point(x, y);
            }
            catch { }
            return null;
        }


        // ---- Settings panel (Preferences > Plugins) ------------------------------------------------------

        private static Label MakeLabel(string text, Color fore, Color back, Rectangle bounds)
        {
            return new Label
            {
                Text = text, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = fore, BackColor = back, Bounds = bounds
            };
        }

        // Appearance settings of the Loudness box.
        public void BuildAppearanceCards(Control stack)
        {
            try
            {
                Card look = Ui.NewCard(stack, "Loudness Box");
                Ui.AddNumber(look, "Text size", MinFontSize, MaxFontSize, ClampFontSize(overlayFontSize), "pt", v =>
                {
                    overlayFontSize = ClampFontSize(v);
                    SaveFontSize();
                });

                // optional buttons in one row (OFF and ON are always shown)
                string[] buttonNames = { "\u03A9", "BASS", "MID", "TRE" };
                var buttonShown = new bool[buttonNames.Length];
                for (int i = 0; i < buttonShown.Length; i++) buttonShown[i] = IsModeVisible(i + 2, visibleButtonMask);
                Ui.AddChecks(look, "Extra buttons", buttonNames, buttonShown, (i, on) => SetButtonVisible(i + 2, on));
                Ui.AddNote(look, "The OFF / ON switch is always shown.");
            }
            catch (Exception ex) { LogFatal("BuildAppearanceCards", ex); }
        }

        // Preset pairing: which preset each button switches to.
        public void BuildSetupCards(Control stack)
        {
            try { BuildPairingPage(stack); }
            catch (Exception ex) { LogFatal("BuildSetupCards", ex); }
        }

        // Re-reads every setting (after Reset or Load in the settings window).
        public void ReloadSettings()
        {
            overlayFontSize = LoadFontSize();
            visibleButtonMask = LoadVisibleButtonMask();
            LoadPairs();
            if (currentMode != 0 && !IsModeVisible(currentMode, visibleButtonMask)) SetMode(0);
        }

        // Colour of each button, shared by the pairing page (the overlay keeps its own copy).
        private static readonly Color[] ModeColours =
        {
            Color.FromArgb(150, 150, 150),   // OFF
            Color.FromArgb(120, 190, 110),   // ON
            Color.FromArgb(240, 170, 60),    // Omega
            Color.FromArgb(110, 160, 230),   // Bass
            Color.FromArgb(200, 140, 220),   // Mid
            Color.FromArgb(90, 195, 190)     // Tre
        };

        // Pairing page: two lists. Left = base presets (names without " - "). Right = the variants of the chosen base
        // preset (same name, then " - ..."). Select a variant and click the buttons that should switch to it.
        private void BuildPairingPage(Control stack)
        {
            Card how = Ui.NewCard(stack, "How Pairing Works");
            Ui.AddNote(how,
                bridge.Ready
                    ? "Each button on the Loudness box swaps your current EQ preset for one of its variants. Left: base presets (names without \" - \"). " +
                      "Right: the variants of the selected base preset, named \"<base> - ...\". Select a variant, then click the buttons that should switch to it. " +
                      "The dots show which buttons are assigned. Press Refresh presets after adding or renaming presets in MusicBee."
                    : "This MusicBee build is not supported (" + bridge.Error + "). The box is disabled; the appearance settings still apply.");

            Card pairsCard = Ui.NewCard(stack, "Partner Presets");

            const string Divider = " - ";
            string[] allPresets = new string[0];
            var roots = new List<string>();
            var variants = new List<string>();

            // refresh
            Button refresh = Ui.MakeButton("Refresh presets");
            var countLabel = new Label
            {
                Text = "", Font = Ui.Normal, ForeColor = Ui.MutedText, BackColor = Ui.CardBack, AutoSize = true,
                Anchor = AnchorStyles.Left, Margin = new Padding(Ui.S(8), 0, 0, 0)
            };
            var refreshRow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
                BackColor = Ui.CardBack, Margin = Padding.Empty
            };
            refreshRow.Controls.Add(refresh);
            refreshRow.Controls.Add(countLabel);
            Ui.AddRow(pairsCard, "Available presets", refreshRow);

            var layout = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 1, Height = Ui.S(350), BackColor = Ui.CardBack, Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Ui.S(210)));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Ui.AddFull(pairsCard, layout);

            Func<ListBox> newList = () => new ListBox
            {
                Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, IntegralHeight = false, Font = Ui.Normal,
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = Ui.S(30), Margin = Padding.Empty
            };
            Func<string, Label> newHeading = text => new Label
            {
                Text = text, Font = Ui.Bold, ForeColor = Ui.TextColour, BackColor = Ui.CardBack, AutoSize = false,
                AutoEllipsis = true, Height = Ui.S(26), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, Ui.S(2))
            };

            // ---- window 1: base presets ----
            var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Ui.CardBack, Margin = Padding.Empty };
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            ListBox rootList = newList();
            left.Controls.Add(newHeading("Base presets"), 0, 0);
            left.Controls.Add(rootList, 0, 1);
            layout.Controls.Add(left, 0, 0);

            // ---- window 2: variants of the chosen base preset, and the buttons for the chosen variant ----
            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Ui.CardBack, Margin = new Padding(Ui.S(12), 0, 0, 0)
            };
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label rightHeading = newHeading("Variants");
            ListBox variantList = newList();
            var chipCaption = new Label
            {
                Text = "", Font = Ui.Normal, ForeColor = Ui.MutedText, BackColor = Ui.CardBack, AutoSize = true,
                Margin = new Padding(0, Ui.S(6), 0, Ui.S(2))
            };
            var chipRow = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
                BackColor = Ui.CardBack, Margin = Padding.Empty
            };
            right.Controls.Add(rightHeading, 0, 0);
            right.Controls.Add(variantList, 0, 1);
            right.Controls.Add(chipCaption, 0, 2);
            right.Controls.Add(chipRow, 0, 3);
            layout.Controls.Add(right, 1, 0);

            // one row: name on the left, one dot per button (filled in the button's colour when it applies)
            Action<DrawItemEventArgs, string, Func<int, bool>> drawRow = (e, name, dotOn) =>
            {
                bool selected = (e.State & DrawItemState.Selected) != 0;
                using (var back = new SolidBrush(selected ? Ui.DarkButton : Color.White))
                    e.Graphics.FillRectangle(back, e.Bounds);

                int dot = Ui.S(9), gap = Ui.S(5);
                int dotsWidth = (ModeCount - 1) * (dot + gap);
                var textRect = new Rectangle(e.Bounds.X + Ui.S(8), e.Bounds.Y,
                    Math.Max(10, e.Bounds.Width - dotsWidth - Ui.S(22)), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, name, Ui.Normal, textRect, selected ? Color.White : Ui.TextColour,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int x = e.Bounds.Right - dotsWidth - Ui.S(6);
                int y = e.Bounds.Y + (e.Bounds.Height - dot) / 2;
                for (int m = 1; m < ModeCount; m++)
                {
                    var r = new Rectangle(x, y, dot, dot);
                    if (dotOn(m))
                        using (var brush = new SolidBrush(ModeColours[m])) e.Graphics.FillEllipse(brush, r);
                    else
                        using (var pen = new Pen(selected ? Color.FromArgb(150, 150, 150) : Color.FromArgb(200, 200, 205)))
                            e.Graphics.DrawEllipse(pen, r);
                    x += dot + gap;
                }
            };
            rootList.DrawItem += (sender, e) =>
            {
                if (e.Index < 0 || e.Index >= roots.Count) return;
                string name = roots[e.Index];
                drawRow(e, name, m => FindPartner(name, m) != null);
            };
            variantList.DrawItem += (sender, e) =>
            {
                if (e.Index < 0 || e.Index >= variants.Count) return;
                string name = variants[e.Index];
                string root = rootList.SelectedItem as string;
                drawRow(e, name, m => root != null && string.Equals(FindPartner(root, m), name, StringComparison.OrdinalIgnoreCase));
            };

            Action updateChips = null;
            Action fillVariants = null;

            // one toggle chip per button: click = this button switches to the selected variant (click again to clear)
            var chips = new Button[ModeCount - 1];
            for (int m = 1; m < ModeCount; m++)
            {
                int mode = m;
                Button chip = Ui.MakeButton(ModeLabels[m]);
                chip.MinimumSize = new Size(Ui.S(60), Ui.S(34));
                chips[m - 1] = chip;
                chipRow.Controls.Add(chip);
                chip.Click += (s, e) =>
                {
                    string root = rootList.SelectedItem as string;
                    string variant = variantList.SelectedItem as string;
                    if (root == null || variant == null) return;

                    var partners = new string[ModeCount - 1];
                    for (int i = 1; i < ModeCount; i++) partners[i - 1] = FindPartner(root, i) ?? "";
                    partners[mode - 1] = string.Equals(partners[mode - 1], variant, StringComparison.OrdinalIgnoreCase) ? "" : variant;
                    UpdatePair(root, partners);

                    updateChips();
                    rootList.Invalidate();
                    variantList.Invalidate();
                };
            }

            updateChips = () =>
            {
                string root = rootList.SelectedItem as string;
                string variant = variantList.SelectedItem as string;
                bool enabled = root != null && variant != null;
                chipCaption.Text = enabled
                    ? "Buttons that switch to \"" + variant + "\":"
                    : "Select a variant above to choose its buttons.";
                for (int m = 1; m < ModeCount; m++)
                {
                    Button chip = chips[m - 1];
                    bool on = enabled && string.Equals(FindPartner(root, m), variant, StringComparison.OrdinalIgnoreCase);
                    chip.Enabled = enabled;
                    chip.BackColor = on ? ModeColours[m] : Color.FromArgb(250, 250, 252);
                    chip.ForeColor = on ? Color.Black : Ui.TextColour;
                    chip.FlatAppearance.BorderColor = on ? ModeColours[m] : Color.FromArgb(205, 205, 210);
                }
            };

            // window 2 = only the presets named "<chosen base> - ..."
            fillVariants = () =>
            {
                string root = rootList.SelectedItem as string;
                variants.Clear();
                variantList.Items.Clear();
                if (root != null)
                    foreach (string p in allPresets)
                        if (p.StartsWith(root + Divider, StringComparison.OrdinalIgnoreCase))
                        {
                            variants.Add(p);
                        }
                variantList.BeginUpdate();
                variantList.Items.AddRange(variants.ToArray());
                variantList.EndUpdate();

                rightHeading.Text = root == null
                    ? "Variants"
                    : variants.Count > 0
                        ? "Variants of \"" + root + "\""
                        : "No presets named \"" + root + Divider + "...\" found";
                if (variants.Count > 0) variantList.SelectedIndex = 0;
                updateChips();
                rootList.Invalidate();
            };

            // (re)reads every preset MusicBee has
            Action reload = () =>
            {
                RefreshKnownPresets();
                allPresets = knownPresets;

                string keep = rootList.SelectedItem as string;
                if (keep == null)
                {
                    string current = bridge.CurrentName();
                    if (!string.IsNullOrEmpty(current))
                    {
                        int cut = current.IndexOf(Divider, StringComparison.OrdinalIgnoreCase);
                        keep = cut > 0 ? current.Substring(0, cut) : current;
                    }
                }

                roots.Clear();
                rootList.Items.Clear();
                foreach (string p in allPresets)
                    if (p.IndexOf(Divider, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        roots.Add(p);
                    }
                rootList.BeginUpdate();
                rootList.Items.AddRange(roots.ToArray());
                rootList.EndUpdate();
                countLabel.Text = allPresets.Length == 0
                    ? "No EQ presets found"
                    : allPresets.Length + " presets, " + roots.Count + " base";

                int index = 0;
                for (int i = 0; i < roots.Count; i++)
                    if (string.Equals(roots[i], keep, StringComparison.OrdinalIgnoreCase)) { index = i; break; }
                if (roots.Count > 0) rootList.SelectedIndex = index;
                fillVariants();
            };

            rootList.SelectedIndexChanged += (s, e) => fillVariants();
            variantList.SelectedIndexChanged += (s, e) => updateChips();
            refresh.Click += (s, e) => reload();
            reload();
        }




        // ---- MusicBee thread helper ----------------------------------------------------------------------

        private void RunOnMusicBeeThread(Action work)
        {
            Control main = null;
            try
            {
                if (musicBeeMainWindow != IntPtr.Zero)
                    main = Control.FromHandle(musicBeeMainWindow);
            }
            catch { }

            if (main != null && !main.IsDisposed && main.IsHandleCreated)
            {
                try
                {
                    main.BeginInvoke(work);
                    return;
                }
                catch (Exception ex) { Trace("Dispatch to MusicBee's UI thread failed: " + ex.Message); }
            }

            work();
        }

        // ---- Reflection bridge into MusicBee 3.7.9744.34077 ----------------------------------------------

        private sealed class EqBridge
        {
            // Obfuscated names from MusicBee.exe 3.7.9744.34077 (found by reading its IL).
            private const string SettingsType = "#=zGoHxPKM_Q6D3vbc_wFPi26lao49D+#=zBG7LcXQ=";   // settings holder
            private const string NameFieldName = "#=zhJScViB0_JQBEOO4WA==";                      // static string: current preset name
            private const string EngineType = "#=zQbgpn8o1iIy08e6Sw2f7BJg=";                     // applies a preset to the audio engine
            private const string ApplyMethodName = "#=zdlMiO6fWQ6keCckVtA==";                    // static void (Preset, bool enabled)
            private const string LookupType = "#=zi8C7$o$YcDrSsOhuIUEiN7lJAzKmUm2JRQ==";         // preset loader / cache
            private const string LookupMethodName = "#=zcyaCgDw=";                               // static Preset (string name)
            private const string FolderFieldName = "#=zR2CWZT0vrQs7";                            // static path wrapper: ...\Equaliser
            private const string CacheFieldName = "#=z2YW8Mh8=";                                 // static Dictionary<string, Preset>
            private const string PresetNameFieldName = "#=zz_V5CiI=";                            // Preset.Name

            private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

            private FieldInfo nameField;
            private MethodInfo applyMethod;
            private MethodInfo lookupMethod;
            private FieldInfo folderField;
            private FieldInfo cacheField;
            private FieldInfo presetNameField;

            public bool Ready;
            public string Error = "not resolved";

            public void Resolve()
            {
                try
                {
                    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        Type settings = assembly.GetType(SettingsType, false);
                        if (settings == null) continue;

                        Type engine = assembly.GetType(EngineType, false);
                        Type lookup = assembly.GetType(LookupType, false);
                        if (engine == null || lookup == null) { Error = "equaliser classes not found"; return; }

                        nameField = settings.GetField(NameFieldName, All);
                        lookupMethod = lookup.GetMethod(LookupMethodName, All, null, new[] { typeof(string) }, null);
                        folderField = lookup.GetField(FolderFieldName, All);
                        cacheField = lookup.GetField(CacheFieldName, All);

                        foreach (MethodInfo m in engine.GetMethods(All))
                        {
                            if (m.Name != ApplyMethodName) continue;
                            ParameterInfo[] ps = m.GetParameters();
                            if (ps.Length == 2 && ps[1].ParameterType == typeof(bool)) { applyMethod = m; break; }
                        }

                        if (nameField == null) { Error = "preset name field not found"; return; }
                        if (lookupMethod == null) { Error = "preset lookup not found"; return; }
                        if (applyMethod == null) { Error = "preset apply not found"; return; }
                        if (lookupMethod.ReturnType != applyMethod.GetParameters()[0].ParameterType)
                        { Error = "preset types do not match"; return; }

                        presetNameField = lookupMethod.ReturnType.GetField(PresetNameFieldName, All);
                        Ready = true;
                        Error = "";
                        return;
                    }
                    Error = "MusicBee classes not found" + Diagnose();
                }
                catch (Exception ex) { Error = ex.Message; Ready = false; }
            }

            // Says which MusicBee this is and how much of the expected structure is present.
            private static string Diagnose()
            {
                var sb = new StringBuilder();
                try
                {
                    ProcessModule m = Process.GetCurrentProcess().MainModule;
                    sb.Append(" [MusicBee " + m.FileVersionInfo.FileVersion + " at " + m.FileName + "]");
                }
                catch { }
                try
                {
                    Assembly entry = Assembly.GetEntryAssembly();
                    sb.Append(" [entry=" + (entry == null ? "null" : entry.FullName) + "]");
                    if (entry != null)
                    {
                        Type outer = entry.GetType("#=zGoHxPKM_Q6D3vbc_wFPi26lao49D", false);
                        sb.Append(" [outerType=" + (outer != null) + "]");
                        if (outer != null)
                            sb.Append(" [nestedType=" + (outer.GetNestedType("#=zBG7LcXQ=", All) != null) + "]");

                        Type[] types;
                        try { types = entry.GetTypes(); }
                        catch (ReflectionTypeLoadException ex) { types = ex.Types; }
                        sb.Append(" [typeCount=" + (types == null ? 0 : types.Length) + "]");
                        if (types != null)
                        {
                            int shown = 0;
                            foreach (Type t in types)
                            {
                                if (t == null) continue;
                                sb.Append(" [sample=" + t.FullName + "]");
                                if (++shown >= 3) break;
                            }
                        }
                    }
                }
                catch (Exception ex) { sb.Append(" [diagnosis failed: " + ex.Message + "]"); }
                return sb.ToString();
            }

            public string CurrentName()
            {
                try { return nameField == null ? null : nameField.GetValue(null) as string; }
                catch { return null; }
            }

            // Loads the named preset and applies it to the audio engine (MusicBee's UI thread only).
            // 'enabled' is MusicBee's own "equaliser on" flag for the apply call.
            public bool SwitchTo(string name, bool enabled)
            {
                if (!Ready || string.IsNullOrEmpty(name)) return false;

                object preset = lookupMethod.Invoke(null, new object[] { name });
                if (preset == null) return false;

                // MusicBee falls back to its default preset for unknown names, so check we got the one we asked for.
                if (presetNameField != null)
                {
                    string found = presetNameField.GetValue(preset) as string;
                    if (found != null && !string.Equals(found, name, StringComparison.OrdinalIgnoreCase)) return false;
                }

                applyMethod.Invoke(null, new object[] { preset, enabled });
                return string.Equals(CurrentName(), name, StringComparison.OrdinalIgnoreCase) || presetNameField == null;
            }

            public string[] ListPresets(string storagePath)
            {
                var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                // 1. presets MusicBee already has in memory
                try
                {
                    IDictionary cache = cacheField == null ? null : cacheField.GetValue(null) as IDictionary;
                    if (cache != null)
                    {
                        var keys = new List<string>();
                        foreach (object key in cache.Keys) { string k = key as string; if (k != null) keys.Add(k); }
                        foreach (string k in keys) names[k] = k;
                    }
                }
                catch { }

                // 2. *.sde files in MusicBee's Equaliser folder
                var folders = new List<string>();
                try
                {
                    object folder = folderField == null ? null : folderField.GetValue(null);
                    if (folder != null) folders.Add(folder.ToString());
                }
                catch { }
                try
                {
                    if (!string.IsNullOrEmpty(storagePath))
                    {
                        folders.Add(Path.Combine(storagePath, "Equaliser"));
                        DirectoryInfo parent = Directory.GetParent(storagePath.TrimEnd('\\', '/'));
                        if (parent != null) folders.Add(Path.Combine(parent.FullName, "Equaliser"));
                    }
                    folders.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Equaliser"));
                }
                catch { }

                foreach (string folder in folders)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) continue;
                        foreach (string file in Directory.GetFiles(folder, "*.sde"))
                        {
                            string n = Path.GetFileNameWithoutExtension(file);
                            if (!string.IsNullOrEmpty(n)) names[n] = n;
                        }
                    }
                    catch { }
                }

                names.Remove("Manual");
                names.Remove("Auto-Select by Genre");
                string cur = CurrentName();
                if (!string.IsNullOrEmpty(cur) && !string.Equals(cur, "Manual", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(cur, "Auto-Select by Genre", StringComparison.OrdinalIgnoreCase))
                    names[cur] = cur;

                var list = new List<string>(names.Values);
                list.Sort(StringComparer.OrdinalIgnoreCase);
                return list.ToArray();
            }
        }

        // ---- Overlay host --------------------------------------------------------------------------------

        private void ShowOverlayNotice(string text, int milliseconds)
        {
            PluginLog.Message("Loudness: " + text);
        }
    }

    // ===== OutputDeviceModule.cs =======================================
    // Shows the active audio output device in a small overlay on MusicBee's toolbar.
    // Scroll the mouse wheel over it (or right-click) to switch to the previous / next output device.
    // Uses only MusicBee's public API: Player_GetOutputDevices and Player_SetOutputDevice.
    internal sealed class OutputDeviceModule
    {
        private MusicBeeApiInterface mbApiInterface;

        private Thread toolbarOverlayThread;
        private ToolbarOverlay toolbarOverlay;
        private volatile bool toolbarOverlayStopping;
        private Point? savedToolbarCenter;
        private const int DefaultOverlayFontSize = 9;
        private const int MinimumOverlayFontSize = 6;
        private const int MaximumOverlayFontSize = 24;
        private volatile int overlayFontSize = DefaultOverlayFontSize;
        private volatile bool overlayPositionLocked;
        private static readonly Color DefaultTextColour = Color.FromArgb(96, 96, 96);
        private volatile int overlayTextColourArgb = DefaultTextColour.ToArgb();
        private const string TextColourFileName = "OutputDevice.textcolour";
        private string storagePath;
        private IntPtr musicBeeMainWindow;

        private const string DevicePrefsFileName = "OutputDevice.devices";

        private sealed class DevicePref
        {
            public bool Hidden;
            public string Label = "";
            public string IconPath = "";
        }

        // Per-device settings keyed by the device name MusicBee reports. The dictionary is never modified once
        // published (copy-on-write), so the overlay thread and MusicBee's thread can read it without locking.
        private volatile Dictionary<string, DevicePref> devicePrefs = new Dictionary<string, DevicePref>();
        private readonly object prefsLock = new object();

        private void LoadDevicePrefs()
        {
            var loaded = new Dictionary<string, DevicePref>();
            try
            {
                string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), DevicePrefsFileName);
                foreach (string line in SettingsStore.ReadAllLines(path))
                {
                    string[] parts = line.Split('\t');
                    if (parts.Length < 3 || parts[2].Length == 0) continue;
                    loaded[parts[2]] = new DevicePref { Hidden = parts[0] == "1", Label = parts[1], IconPath = parts.Length > 3 ? parts[3] : "" };
                }
            }
            catch { }
            devicePrefs = loaded;
        }

        private void UpdateDevicePref(string deviceName, bool hidden, string label, string iconPath)
        {
            if (string.IsNullOrEmpty(deviceName)) return;
            lock (prefsLock)
            {
                var copy = new Dictionary<string, DevicePref>(devicePrefs);
                copy[deviceName] = new DevicePref { Hidden = hidden, Label = (label ?? "").Trim(), IconPath = iconPath ?? "" };
                devicePrefs = copy;
                try
                {
                    string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), DevicePrefsFileName);
                    var lines = new List<string>();
                    foreach (var pair in copy)
                    {
                        if (!pair.Value.Hidden && pair.Value.Label.Length == 0 && pair.Value.IconPath.Length == 0) continue;   // defaults need no entry
                        string safeLabel = pair.Value.Label.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
                        string safeIcon = pair.Value.IconPath.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
                        lines.Add((pair.Value.Hidden ? "1" : "0") + "\t" + safeLabel + "\t" + pair.Key + "\t" + safeIcon);
                    }
                    SettingsStore.WriteAllLines(path, lines.ToArray());
                }
                catch (Exception ex) { Trace("Saving device settings failed: " + ex.Message); }
            }
        }

        private string DisplayNameFor(string deviceName)
        {
            if (string.IsNullOrEmpty(deviceName)) return deviceName;
            DevicePref pref;
            if (devicePrefs.TryGetValue(deviceName, out pref) && pref.Label.Length > 0) return pref.Label;
            return deviceName;
        }

        private const string FontFileName = "OutputDevice.overlayfont";
        private const string PositionFileName = "OutputDevice.CaptionBar.position";
        private const string PositionLockFileName = "OutputDevice.CaptionBar.positionlock";

        public void Init(MusicBeeApiInterface api)
        {
            mbApiInterface = api;
            try { storagePath = mbApiInterface.Setting_GetPersistentStoragePath(); } catch { }
            try { musicBeeMainWindow = mbApiInterface.MB_GetWindowHandle(); } catch { }
            overlayFontSize = LoadOverlayFontSize();
            savedToolbarCenter = LoadToolbarCenter();
            overlayPositionLocked = LoadPositionLocked();
            LoadDevicePrefs();
            LoadOverlayTextColour();
            // the combined toolbar box (see ToolbarBar) shows the device; no separate overlay is started
        }

        // ---- feeds the combined toolbar box ----

        internal string BarText() { return GetOverlayText(); }
        internal void BarCycle(int direction) { CycleDevice(direction); }
        internal string BarIconPath()
        {
            string device = cachedActiveDevice;
            DevicePref pref;
            return device != null && devicePrefs.TryGetValue(device, out pref) ? pref.IconPath : null;
        }
        internal int OverlayFontSize { get { return overlayFontSize; } }

        // Appearance settings of the Output Device part of the combined box.
        public void AddSegmentSettings(Card card)
        {
            BarSettings.AddPercent(card, BarSettings.OutputIconStretchHorizontal);
            BarSettings.AddPercent(card, BarSettings.OutputIconStretchVertical);
        }

        // One row per output device MusicBee currently reports: Show tick box, name, short name.
        public void BuildSetupCards(Control stack)
        {
            try
            {
                string[] deviceNames = new string[0];
                try
                {
                    string[] names;
                    string active;
                    if (mbApiInterface.Player_GetOutputDevices(out names, out active) && names != null)
                        deviceNames = names;
                }
                catch (Exception ex) { Trace("Settings: device list failed: " + ex.Message); }

                Card devices = Ui.NewCard(stack, "Output Devices");
                Ui.AddNote(devices, "Scroll the mouse wheel over the Output Device part of the toolbar box to switch device; right-click the box to open these settings. Untick a device to skip it when scrolling. A short name replaces the long name inside the box, and Icon... sets a PNG shown for that device.");
                if (deviceNames.Length == 0)
                {
                    Ui.AddNote(devices, "No output devices reported by MusicBee.");
                    return;
                }

                var grid = new TableLayoutPanel
                {
                    AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 4,
                    BackColor = Ui.CardBack, Margin = Padding.Empty
                };
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                Ui.AddFull(devices, grid);

                Func<string, Label> header = text => new Label
                {
                    Text = text, Font = Ui.Bold, ForeColor = Ui.MutedText, BackColor = Ui.CardBack, AutoSize = true,
                    Margin = new Padding(Ui.S(3), 0, Ui.S(3), Ui.S(4))
                };
                grid.Controls.Add(header("Show"), 0, 0);
                grid.Controls.Add(header("Output device"), 1, 0);
                grid.Controls.Add(header("Short name"), 2, 0);
                grid.Controls.Add(header("Icon"), 3, 0);

                var tip = new ToolTip();
                int rowIndex = 1;
                foreach (string deviceName in deviceNames)
                {
                    string name = deviceName;
                    DevicePref pref;
                    devicePrefs.TryGetValue(name, out pref);

                    var showBox = new CheckBox
                    {
                        Checked = pref == null || !pref.Hidden, AutoSize = true, BackColor = Ui.CardBack,
                        Anchor = AnchorStyles.None, Margin = new Padding(Ui.S(14), 0, Ui.S(6), 0)
                    };
                    TextBox nameBox = Ui.MakeTextBox();
                    nameBox.Text = name;
                    nameBox.ReadOnly = true;
                    TextBox shortBox = Ui.MakeTextBox();
                    shortBox.Text = pref == null ? "" : pref.Label;
                    string iconPath = pref == null ? "" : pref.IconPath;
                    tip.SetToolTip(nameBox, name);
                    tip.SetToolTip(showBox, "Untick to skip this device when cycling");
                    showBox.CheckedChanged += (s, e) => UpdateDevicePref(name, !showBox.Checked, shortBox.Text, iconPath);
                    shortBox.TextChanged += (s, e) => UpdateDevicePref(name, !showBox.Checked, shortBox.Text, iconPath);
                    FlowLayoutPanel iconPicker = Ui.MakeIconPicker(() => iconPath, p =>
                    {
                        iconPath = p;
                        UpdateDevicePref(name, !showBox.Checked, shortBox.Text, iconPath);
                        RefreshOverlayNow();
                    });
                    grid.Controls.Add(showBox, 0, rowIndex);
                    grid.Controls.Add(nameBox, 1, rowIndex);
                    grid.Controls.Add(shortBox, 2, rowIndex);
                    grid.Controls.Add(iconPicker, 3, rowIndex);
                    rowIndex++;
                }
                devices.Disposed += (s, e) => tip.Dispose();
            }
            catch (Exception ex) { Trace("Settings failed: " + ex); }
        }

        // Re-reads every setting (after Reset or Load in the settings window).
        public void ReloadSettings()
        {
            overlayFontSize = LoadOverlayFontSize();
            overlayPositionLocked = LoadPositionLocked();
            overlayTextColourArgb = DefaultTextColour.ToArgb();
            LoadOverlayTextColour();
            LoadDevicePrefs();
            RefreshOverlayNow();
        }

        public void SaveSettings()
        {
            try
            {
                string dir = !string.IsNullOrEmpty(storagePath) ? storagePath : mbApiInterface.Setting_GetPersistentStoragePath();
                SettingsStore.WriteAllText(Path.Combine(dir, FontFileName), overlayFontSize.ToString(CultureInfo.InvariantCulture));
            }
            catch (Exception ex) { Trace("SaveSettings failed: " + ex.Message); }
        }

        public void Close(PluginCloseReason reason)
        {
            StopToolbarOverlay();
        }

        public void Uninstall() { }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            if (type == NotificationType.PluginStartup || type == NotificationType.PlayStateChanged)
            {
                lastDeviceRefreshTicks = 0;   // pick up the device list again soon
                if (type == NotificationType.PluginStartup) Trace("PluginStartup; integrated output-device control ready");
            }
        }

        private void Trace(string message)
        {
            PluginLog.Message("Output Device: " + message);
        }

        // ---- Output device handling -------------------------------------------------------------------------

        private string[] cachedDevices = new string[0];
        private volatile string cachedActiveDevice;
        private long lastDeviceRefreshTicks;
        private int deviceRefreshRunning;
        private const long DeviceRefreshIntervalTicks = 2 * TimeSpan.TicksPerSecond;

        // Called every ~500 ms from the overlay thread. MusicBee's API is only touched on MusicBee's own UI thread,
        // so this just returns the cached name and schedules a refresh when the cache is stale.
        private string GetOverlayText()
        {
            string notice = overlayNotice;
            if (!string.IsNullOrEmpty(notice) &&
                DateTime.UtcNow.Ticks < Interlocked.Read(ref overlayNoticeUntilTicks))
                return notice;

            if (DateTime.UtcNow.Ticks - Interlocked.Read(ref lastDeviceRefreshTicks) > DeviceRefreshIntervalTicks &&
                Interlocked.CompareExchange(ref deviceRefreshRunning, 1, 0) == 0)
            {
                RunOnMusicBeeThread(() =>
                {
                    try { QueryDevices(); }
                    finally { Interlocked.Exchange(ref deviceRefreshRunning, 0); }
                });
            }
            return DisplayNameFor(cachedActiveDevice);
        }

        // Must run on MusicBee's UI thread.
        private bool QueryDevices()
        {
            try
            {
                string[] names;
                string active;
                bool ok = mbApiInterface.Player_GetOutputDevices(out names, out active);
                Interlocked.Exchange(ref lastDeviceRefreshTicks, DateTime.UtcNow.Ticks);
                if (!ok || names == null) return false;
                cachedDevices = names;
                cachedActiveDevice = active;
                return true;
            }
            catch (Exception ex)
            {
                Trace("Player_GetOutputDevices failed: " + ex.Message);
                return false;
            }
        }

        private void CycleDevice(int direction)
        {
            RunOnMusicBeeThread(() =>
            {
                try
                {
                    if (!QueryDevices() || cachedDevices.Length == 0)
                    {
                        ShowOverlayNotice("NO DEVICES", 1500);
                        return;
                    }
                    if (cachedDevices.Length == 1)
                    {
                        ShowOverlayNotice("ONLY ONE DEVICE", 1500);
                        return;
                    }

                    // Step through the full list in the requested direction, skipping devices you un-ticked in settings.
                    int start = Array.IndexOf(cachedDevices, cachedActiveDevice);
                    int count = cachedDevices.Length;
                    Dictionary<string, DevicePref> prefs = devicePrefs;
                    string target = null;
                    for (int step = 1; step <= count; step++)
                    {
                        int idx = start < 0
                            ? (direction >= 0 ? step - 1 : count - step)
                            : (((start + (direction >= 0 ? step : -step)) % count) + count) % count;
                        string candidate = cachedDevices[idx];
                        if (candidate == cachedActiveDevice) continue;
                        DevicePref pref;
                        if (prefs.TryGetValue(candidate, out pref) && pref.Hidden) continue;
                        target = candidate;
                        break;
                    }
                    if (target == null)
                    {
                        ShowOverlayNotice("NO OTHER DEVICE", 1500);
                        return;
                    }

                    if (mbApiInterface.Player_SetOutputDevice(target))
                    {
                        cachedActiveDevice = target;
                        Trace("Output device -> " + target);
                        Interlocked.Exchange(ref lastDeviceRefreshTicks, 0);   // verify with MusicBee on the next tick
                    }
                    else
                    {
                        Trace("Player_SetOutputDevice refused: " + target);
                        ShowOverlayNotice("DEVICE ERROR", 1500);
                    }
                    RefreshOverlayNow();
                }
                catch (Exception ex)
                {
                    Trace("CycleDevice failed: " + ex);
                    ShowOverlayNotice("DEVICE ERROR", 1500);
                }
            });
        }

        private void RunOnMusicBeeThread(Action work)
        {
            Control main = null;
            try
            {
                if (musicBeeMainWindow != IntPtr.Zero)
                    main = Control.FromHandle(musicBeeMainWindow);
            }
            catch { }

            if (main != null && !main.IsDisposed && main.IsHandleCreated)
            {
                try
                {
                    main.BeginInvoke(work);
                    return;
                }
                catch (Exception ex) { Trace("Dispatch to MusicBee's UI thread failed: " + ex.Message); }
            }

            work();
        }

        // ---- Overlay host -----------------------------------------------------------------------------------

        private void StartToolbarOverlay()
        {
            toolbarOverlayStopping = false;
            toolbarOverlayThread = new Thread(() =>
            {
                toolbarOverlay = new ToolbarOverlay(
                    GetOverlayText,
                    () => toolbarOverlayStopping,
                    CycleDevice,
                    savedToolbarCenter,
                    SaveToolbarCenter,
                    () => overlayPositionLocked,
                    () => overlayFontSize,
                    GetOverlayTextColour);
                Application.Run(toolbarOverlay);
                toolbarOverlay = null;
            })
            {
                IsBackground = true,
                Name = "Output Device Caption Bar"
            };
            toolbarOverlayThread.SetApartmentState(ApartmentState.STA);
            toolbarOverlayThread.Start();
        }

        private Point? LoadToolbarCenter()
        {
            try
            {
                string path = Path.Combine(mbApiInterface.Setting_GetPersistentStoragePath(), PositionFileName);
                string[] values = SettingsStore.ReadAllText(path).Split(',');
                int x;
                int y;
                if (values.Length == 2 &&
                    int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out x) &&
                    int.TryParse(values[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out y) &&
                    x >= 0 && y >= 0)
                    return new Point(x, y);
            }
            catch { }
            return null;
        }

        private bool LoadPositionLocked()
        {
            try
            {
                string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), PositionLockFileName);
                return SettingsStore.ReadAllText(path).Trim() == "1";
            }
            catch { return false; }
        }


        private void SaveToolbarCenter(Point center)
        {
            try
            {
                string path = Path.Combine(mbApiInterface.Setting_GetPersistentStoragePath(), PositionFileName);
                SettingsStore.WriteAllText(path,
                    center.X.ToString(CultureInfo.InvariantCulture) + "," +
                    center.Y.ToString(CultureInfo.InvariantCulture));
                savedToolbarCenter = center;
            }
            catch (Exception ex) { Trace("Toolbar position save failed: " + ex.Message); }
        }

        private Color GetOverlayTextColour()
        {
            return Color.FromArgb(overlayTextColourArgb | unchecked((int)0xFF000000));
        }

        private void LoadOverlayTextColour()
        {
            try
            {
                string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), TextColourFileName);
                string text = SettingsStore.ReadAllText(path).Trim().TrimStart('#');
                int rgb;
                if (text.Length == 6 && int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb))
                    overlayTextColourArgb = rgb | unchecked((int)0xFF000000);
            }
            catch { }
        }


        private int LoadOverlayFontSize()
        {
            try
            {
                string path = Path.Combine(storagePath ?? mbApiInterface.Setting_GetPersistentStoragePath(), FontFileName);
                int value;
                if (int.TryParse(SettingsStore.ReadAllText(path), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                    && value >= MinimumOverlayFontSize && value <= MaximumOverlayFontSize)
                    return value;
            }
            catch { }
            return DefaultOverlayFontSize;
        }

        private volatile string overlayNotice;
        private long overlayNoticeUntilTicks;

        private void ShowOverlayNotice(string text, int milliseconds)
        {
            overlayNotice = text;
            Interlocked.Exchange(ref overlayNoticeUntilTicks, DateTime.UtcNow.AddMilliseconds(milliseconds).Ticks);
            RefreshOverlayNow();
        }

        private void RefreshOverlayNow()
        {
            Action refreshBar = BarHub.Refresh;
            if (refreshBar != null) refreshBar();
            ToolbarOverlay overlay = toolbarOverlay;
            if (overlay == null || overlay.IsDisposed || !overlay.IsHandleCreated) return;
            try { overlay.BeginInvoke((Action)(() => overlay.RefreshNow())); }
            catch { }
        }

        private void StopToolbarOverlay()
        {
            toolbarOverlayStopping = true;
            ToolbarOverlay overlay = toolbarOverlay;
            if (overlay == null || overlay.IsDisposed || !overlay.IsHandleCreated) return;
            try { overlay.BeginInvoke((Action)(() => overlay.Close())); }
            catch { }
        }

        private sealed class ToolbarOverlay : Form
        {
            private readonly Func<string> getDeviceName;
            private readonly Func<bool> shouldStop;
            private readonly Action<int> cycleDevice;
            private readonly Action<Point> saveCenter;
            private readonly Func<bool> getPositionLocked;
            private readonly Func<int> getFontSize;
            private readonly Func<Color> getTextColour;
            // Draws its text centred by the real visible pixels (ink), not by the font's line box.
            // This keeps symbols/emoji (which come from fallback fonts with odd bearings) visually centred.
            private sealed class InkLabel : Control
            {
                private const TextFormatFlags MeasureFlags = TextFormatFlags.Left | TextFormatFlags.Top |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
                private Rectangle ink;
                private Size lineBox;
                private bool inkValid;

                public InkLabel()
                {
                    SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                             ControlStyles.SupportsTransparentBackColor, true);
                }

                protected override void OnTextChanged(EventArgs e) { inkValid = false; base.OnTextChanged(e); Invalidate(); }
                protected override void OnFontChanged(EventArgs e) { inkValid = false; base.OnFontChanged(e); Invalidate(); }

                private void EnsureInk()
                {
                    if (inkValid) return;
                    inkValid = true;
                    string text = Text ?? "";
                    lineBox = TextRenderer.MeasureText(text, Font, new Size(int.MaxValue, int.MaxValue), MeasureFlags);
                    ink = new Rectangle(0, 0, lineBox.Width, lineBox.Height);
                    if (text.Length == 0 || lineBox.Width <= 0 || lineBox.Height <= 0) return;
                    try
                    {
                        const int margin = 8;
                        using (var bmp = new Bitmap(lineBox.Width + margin * 2, lineBox.Height + margin * 2))
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Color.White);
                            TextRenderer.DrawText(g, text, Font, new Point(margin, margin), Color.Black, Color.White, MeasureFlags);
                            int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
                            for (int y = 0; y < bmp.Height; y++)
                                for (int x = 0; x < bmp.Width; x++)
                                {
                                    Color c = bmp.GetPixel(x, y);
                                    if (c.R + c.G + c.B < 600)
                                    {
                                        if (x < minX) minX = x;
                                        if (x > maxX) maxX = x;
                                        if (y < minY) minY = y;
                                        if (y > maxY) maxY = y;
                                    }
                                }
                            if (maxX >= minX && maxY >= minY)
                                ink = new Rectangle(minX - margin, minY - margin, maxX - minX + 1, maxY - minY + 1);
                        }
                    }
                    catch { }
                }

                public override Size GetPreferredSize(Size proposedSize)
                {
                    EnsureInk();
                    return new Size(ink.Width + Padding.Horizontal, Math.Max(ink.Height, lineBox.Height) + Padding.Vertical);
                }

                protected override void OnPaintBackground(PaintEventArgs e) { }

                protected override void OnPaint(PaintEventArgs e)
                {
                    using (var brush = new SolidBrush(BackColor)) e.Graphics.FillRectangle(brush, ClientRectangle);
                    if (string.IsNullOrEmpty(Text)) return;
                    EnsureInk();
                    Rectangle area = ClientRectangle;
                    if (ink.Width + Padding.Horizontal > area.Width)
                    {
                        Rectangle padded = new Rectangle(area.X + Padding.Left, area.Y, Math.Max(1, area.Width - Padding.Horizontal), area.Height);
                        TextRenderer.DrawText(e.Graphics, Text, Font, padded, ForeColor, BackColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                        return;
                    }
                    int x = area.X + (area.Width - ink.Width) / 2 - ink.X;
                    int y = area.Y + (area.Height - ink.Height) / 2 - ink.Y;
                    TextRenderer.DrawText(e.Graphics, Text, Font, new Point(x, y), ForeColor, BackColor, MeasureFlags);
                }
            }

            private readonly InkLabel presetText;
            private readonly System.Windows.Forms.Timer positionTimer;
            private Region roundedRegion;
            private Rectangle lastPosition;
            private IntPtr musicBeeWindow;
            private Point mainClientOrigin;
            private Point userOffset;
            private Point dragCursorOffset;
            private bool hasUserOffset;
            private bool dragging;
            private bool pendingClick;
            private bool pendingRightClick;
            private bool hovering;
            private bool pressed;
            private readonly ToolTip hintTip = new ToolTip();
            private static readonly Color NormalColour = Color.FromArgb(210, 210, 210);
            private static readonly Color HoverColour = Color.FromArgb(226, 226, 226);
            private static readonly Color PressedColour = Color.FromArgb(186, 186, 186);

            public ToolbarOverlay(Func<string> getDeviceName, Func<bool> shouldStop, Action<int> cycleDevice,
                Point? initialCenter, Action<Point> saveCenter, Func<bool> getPositionLocked, Func<int> getFontSize,
                Func<Color> getTextColour)
            {
                this.getFontSize = getFontSize;
                this.getTextColour = getTextColour;
                this.getDeviceName = getDeviceName;
                this.shouldStop = shouldStop;
                this.cycleDevice = cycleDevice;
                this.saveCenter = saveCenter;
                this.getPositionLocked = getPositionLocked;
                if (initialCenter.HasValue)
                {
                    userOffset = initialCenter.Value;
                    hasUserOffset = true;
                }
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                TopMost = true;
                BackColor = Color.FromArgb(210, 210, 210);
                Padding = new Padding(1);
                DoubleBuffered = true;
                Size = new Size(280, 24);

                presetText = new InkLabel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.FromArgb(210, 210, 210),
                    ForeColor = Color.FromArgb(96, 96, 96),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Padding = new Padding(3, 0, 3, 0),
                    Margin = Padding.Empty
                };
                Controls.Add(presetText);
                EnableDragging(this);
                EnableDragging(presetText);
                hintTip.SetToolTip(presetText, getPositionLocked()
                    ? "Scroll: previous / next output device\nRight-click: settings\nPosition locked"
                    : "Scroll: previous / next output device\nRight-click: settings\nDrag: move");
                MouseEnter += (s, e) => SetHover(true);
                MouseLeave += (s, e) => SetHover(IsCursorInside());
                presetText.MouseEnter += (s, e) => SetHover(true);
                presetText.MouseLeave += (s, e) => SetHover(IsCursorInside());
                Resize += (s, e) => UpdateRoundedRegion();
                UpdateRoundedRegion();

                positionTimer = new System.Windows.Forms.Timer { Interval = 500 };
                positionTimer.Tick += (s, e) => UpdateOverlay();
                Shown += (s, e) =>
                {
                    UpdateOverlay();
                    positionTimer.Start();
                };
                FormClosed += (s, e) =>
                {
                    positionTimer.Stop();
                    hintTip.Dispose();
                };
            }

            // Called on the overlay's thread after a click so the new device shows without waiting for the poll.
            public void RefreshNow()
            {
                if (!IsDisposed) UpdateOverlay();
            }

            private bool IsCursorInside()
            {
                return Bounds.Contains(Cursor.Position);
            }

            private void SetHover(bool value)
            {
                if (hovering == value) return;
                hovering = value;
                ApplyVisualState();
            }

            private void ApplyVisualState()
            {
                Color colour = pressed ? PressedColour : hovering ? HoverColour : NormalColour;
                BackColor = colour;
                presetText.BackColor = colour;
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams parameters = base.CreateParams;
                    parameters.ExStyle |= 0x00000080 | 0x08000000;
                    return parameters;
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(150, 150, 150), 1f))
                using (GraphicsPath borderPath = CreateRoundedPath(new RectangleF(
                    0.5f, 0.5f, Math.Max(0, Width - 1f), Math.Max(0, Height - 1f)), 5f))
                    e.Graphics.DrawPath(pen, borderPath);
            }

            private void UpdateRoundedRegion()
            {
                if (Width <= 0 || Height <= 0) return;

                Region nextRegion;
                using (GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), 5f))
                    nextRegion = new Region(path);

                Region previousRegion = roundedRegion;
                roundedRegion = nextRegion;
                Region = nextRegion;
                previousRegion?.Dispose();
                Invalidate();
            }

            private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
            {
                float diameter = radius * 2;
                var path = new GraphicsPath();
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }

            private void EnableDragging(Control control)
            {
                control.Cursor = Cursors.Hand;
                control.MouseDown += BeginDrag;
                control.MouseMove += DragMove;
                control.MouseUp += EndDrag;
                control.MouseWheel += OnWheel;
            }

            private int wheelAccumulator;
            private int lastWheelStepTick;

            // Wheel down = next device, wheel up = previous. Touchpads send many small deltas, so one step needs a
            // full notch (120) and steps are spaced at least 150 ms apart.
            private void OnWheel(object sender, MouseEventArgs e)
            {
                wheelAccumulator += e.Delta;
                if (Math.Abs(wheelAccumulator) < 120) return;

                int direction = wheelAccumulator < 0 ? 1 : -1;
                wheelAccumulator = 0;
                int now = Environment.TickCount;
                if (unchecked(now - lastWheelStepTick) < 150) return;

                lastWheelStepTick = now;
                cycleDevice(direction);
            }

            private void BeginDrag(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    pendingRightClick = true;
                    pressed = true;
                    ApplyVisualState();
                    ((Control)sender).Capture = true;
                    return;
                }

                if (e.Button != MouseButtons.Left) return;
                if (getPositionLocked()) return;

                pendingClick = true;
                dragging = false;
                dragCursorOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
                ((Control)sender).Capture = true;
            }

            private void DragMove(object sender, MouseEventArgs e)
            {
                if (!pendingClick || (Control.MouseButtons & MouseButtons.Left) == 0) return;

                Point cursor = Cursor.Position;
                int dragThresholdX = Math.Max(1, SystemInformation.DragSize.Width / 2);
                int dragThresholdY = Math.Max(1, SystemInformation.DragSize.Height / 2);
                if (!dragging &&
                    (Math.Abs(cursor.X - (Left + dragCursorOffset.X)) >= dragThresholdX ||
                     Math.Abs(cursor.Y - (Top + dragCursorOffset.Y)) >= dragThresholdY))
                    dragging = true;
                if (!dragging) return;

                int left = cursor.X - dragCursorOffset.X;
                int top = cursor.Y - dragCursorOffset.Y;
                Location = new Point(left, top);
                userOffset = new Point(
                    left + Width / 2 - mainClientOrigin.X,
                    top + Height / 2 - mainClientOrigin.Y);
                hasUserOffset = true;
                lastPosition = Bounds;
            }

            private void EndDrag(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    // Only count it as a click if the button is released over the overlay.
                    bool rightClicked = pendingRightClick && IsCursorInside();
                    pendingRightClick = false;
                    pressed = false;
                    ((Control)sender).Capture = false;
                    ApplyVisualState();
                    if (rightClicked) SettingsWindow.Request?.Invoke();   // right-click opens the settings window
                    return;
                }

                if (e.Button != MouseButtons.Left) return;
                bool positionChanged = dragging;
                pendingClick = false;
                dragging = false;
                ((Control)sender).Capture = false;
                if (positionChanged)
                    saveCenter(userOffset);
            }

            private void UpdateOverlay()
            {
                if (shouldStop())
                {
                    Close();
                    return;
                }

                try
                {
                    float desiredSize = getFontSize();
                    if (desiredSize >= 6f && Math.Abs(presetText.Font.Size - desiredSize) > 0.01f)
                    {
                        Font oldFont = presetText.Font;
                        presetText.Font = new Font("Segoe UI", desiredSize, FontStyle.Bold);
                        oldFont.Dispose();
                    }
                }
                catch { }

                try
                {
                    Color wanted = getTextColour();
                    if (presetText.ForeColor.ToArgb() != wanted.ToArgb()) presetText.ForeColor = wanted;
                }
                catch { }

                string presetName = null;
                try { presetName = getDeviceName(); } catch { }
                string displayText = string.IsNullOrWhiteSpace(presetName)
                    ? "Device unavailable"
                    : presetName.Trim();
                if (!string.Equals(presetText.Text, displayText, StringComparison.Ordinal))
                    presetText.Text = displayText;

                if (musicBeeWindow == IntPtr.Zero || !IsWindow(musicBeeWindow))
                    musicBeeWindow = Process.GetCurrentProcess().MainWindowHandle;
                IntPtr mainWindow = musicBeeWindow;
                if (mainWindow == IntPtr.Zero || IsIconic(mainWindow) || !IsWindowVisible(mainWindow))
                {
                    Hide();
                    return;
                }

                IntPtr foregroundRoot = GetAncestor(GetForegroundWindow(), 3);
                IntPtr musicBeeRoot = GetAncestor(mainWindow, 3);
                if (foregroundRoot != musicBeeRoot)
                {
                    Hide();
                    return;
                }

                NativeRect clientBounds;
                if (!GetClientRect(mainWindow, out clientBounds))
                {
                    Hide();
                    return;
                }

                NativePoint origin = new NativePoint();
                if (!ClientToScreen(mainWindow, ref origin))
                {
                    Hide();
                    return;
                }

                int clientWidth = clientBounds.Right - clientBounds.Left;
                int clientHeight = clientBounds.Bottom - clientBounds.Top;
                mainClientOrigin = new Point(origin.X, origin.Y);
                int maximumWidth = Math.Min(420, Math.Max(140, (int)(clientWidth * 0.2)));
                // Size the box from the label's own layout (padding included) so the text sits centred in it,
                // including symbols/emoji that a separate measurement gets wrong.
                Size preferred = presetText.GetPreferredSize(Size.Empty);
                int overlayWidth = Math.Min(maximumWidth, Math.Max(1, preferred.Width + 2));
                int overlayHeight = Math.Min(clientHeight, Math.Max(18, preferred.Height + 2));
                const int toolbarBandHeight = 48;
                int centerX = hasUserOffset
                    ? origin.X + userOffset.X
                    : origin.X + (int)(clientWidth * 0.62);
                int centerY = hasUserOffset
                    ? origin.Y + userOffset.Y
                    : origin.Y + toolbarBandHeight / 2;
                int left = centerX - overlayWidth / 2;
                int top = centerY - overlayHeight / 2;
                left = Math.Max(origin.X, Math.Min(left, origin.X + clientWidth - overlayWidth));
                top = Math.Max(origin.Y, Math.Min(top, origin.Y + clientHeight - overlayHeight));
                var newPosition = new Rectangle(left, top, overlayWidth, overlayHeight);

                if (!dragging && newPosition != lastPosition)
                {
                    SetWindowPos(Handle, new IntPtr(-1), newPosition.X, newPosition.Y,
                        newPosition.Width, newPosition.Height, 0x0010 | 0x0040);
                    lastPosition = newPosition;
                }
                if (!Visible) Show();
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NativeRect
            {
                public int Left;
                public int Top;
                public int Right;
                public int Bottom;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NativePoint
            {
                public int X;
                public int Y;
            }

            [DllImport("user32.dll")]
            private static extern IntPtr GetForegroundWindow();

            [DllImport("user32.dll")]
            private static extern IntPtr GetAncestor(IntPtr windowHandle, uint flags);

            [DllImport("user32.dll")]
            private static extern bool IsWindow(IntPtr windowHandle);

            [DllImport("user32.dll")]
            private static extern bool IsWindowVisible(IntPtr windowHandle);

            [DllImport("user32.dll")]
            private static extern bool IsIconic(IntPtr windowHandle);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool GetClientRect(IntPtr windowHandle, out NativeRect rect);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool ClientToScreen(IntPtr windowHandle, ref NativePoint point);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool SetWindowPos(IntPtr windowHandle, IntPtr insertAfter,
                int x, int y, int width, int height, uint flags);
        }
    }
}

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        public const short PluginInfoVersion = 1;
        public const short MinInterfaceVersion = 43;
        public const short MinApiRevision = 57;

        [StructLayout(LayoutKind.Sequential)]
        public struct MusicBeeApiInterface
        {
            public void Initialise(IntPtr apiInterfacePtr)
            {
                CopyMemory(ref this, apiInterfacePtr, 4);
                if (MusicBeeVersion == MusicBeeVersion.v2_0)
                    // MusicBee version 2.0 - Api methods > revision 25 are not available
                    CopyMemory(ref this, apiInterfacePtr, 456);
                else if (MusicBeeVersion == MusicBeeVersion.v2_1)
                    CopyMemory(ref this, apiInterfacePtr, 516);
                else if (MusicBeeVersion == MusicBeeVersion.v2_2)
                    CopyMemory(ref this, apiInterfacePtr, 584);
                else if (MusicBeeVersion == MusicBeeVersion.v2_3)
                    CopyMemory(ref this, apiInterfacePtr, 596);
                else if (MusicBeeVersion == MusicBeeVersion.v2_4)
                    CopyMemory(ref this, apiInterfacePtr, 604);
                else if (MusicBeeVersion == MusicBeeVersion.v2_5)
                    CopyMemory(ref this, apiInterfacePtr, 648);
                else if (MusicBeeVersion == MusicBeeVersion.v3_0)
                    CopyMemory(ref this, apiInterfacePtr, 652);
                else if (MusicBeeVersion <= MusicBeeVersion.v3_4)
                    CopyMemory(ref this, apiInterfacePtr, 692);
                else if (MusicBeeVersion == MusicBeeVersion.v3_4_1)
                    CopyMemory(ref this, apiInterfacePtr, 696);
                else if (MusicBeeVersion == MusicBeeVersion.v3_5)
                    CopyMemory(ref this, apiInterfacePtr, 700);
                else
                    CopyMemory(ref this, apiInterfacePtr, Marshal.SizeOf(this));
            }
            public MusicBeeVersion MusicBeeVersion
            {
                get {
                    if (ApiRevision <= 25)
                        return MusicBeeVersion.v2_0;
                    else if (ApiRevision <= 31)
                        return MusicBeeVersion.v2_1;
                    else if (ApiRevision <= 33)
                        return MusicBeeVersion.v2_2;
                    else if (ApiRevision <= 38)
                        return MusicBeeVersion.v2_3;
                    else if (ApiRevision <= 43)
                        return MusicBeeVersion.v2_4;
                    else if (ApiRevision <= 47)
                        return MusicBeeVersion.v2_5;
                    else if (ApiRevision <= 48)
                        return MusicBeeVersion.v3_0;
                    else if (ApiRevision <= 53)
                        return MusicBeeVersion.v3_1;
                    else if (ApiRevision < 55)
                        return MusicBeeVersion.v3_4;
                    else if (ApiRevision < 57)
                        return MusicBeeVersion.v3_4_1;
                    else if (ApiRevision < 58)
                        return MusicBeeVersion.v3_5;
                    else
                        return MusicBeeVersion.v3_6;
                }
            }
            public short InterfaceVersion;
            public short ApiRevision;
            public MB_ReleaseStringDelegate MB_ReleaseString;
            public MB_TraceDelegate MB_Trace;
            public Setting_GetPersistentStoragePathDelegate Setting_GetPersistentStoragePath;
            public Setting_GetSkinDelegate Setting_GetSkin;
            public Setting_GetSkinElementColourDelegate Setting_GetSkinElementColour;
            public Setting_IsWindowBordersSkinnedDelegate Setting_IsWindowBordersSkinned;
            public Library_GetFilePropertyDelegate Library_GetFileProperty;
            public Library_GetFileTagDelegate Library_GetFileTag;
            public Library_SetFileTagDelegate Library_SetFileTag;
            public Library_CommitTagsToFileDelegate Library_CommitTagsToFile;
            public Library_GetLyricsDelegate Library_GetLyrics;
            [Obsolete("Use Library_GetArtworkEx")]
            public Library_GetArtworkDelegate Library_GetArtwork;
            public Library_QueryFilesDelegate Library_QueryFiles;
            public Library_QueryGetNextFileDelegate Library_QueryGetNextFile;
            public Player_GetPositionDelegate Player_GetPosition;
            public Player_SetPositionDelegate Player_SetPosition;
            public Player_GetPlayStateDelegate Player_GetPlayState;
            public Player_ActionDelegate Player_PlayPause;
            public Player_ActionDelegate Player_Stop;
            public Player_ActionDelegate Player_StopAfterCurrent;
            public Player_ActionDelegate Player_PlayPreviousTrack;
            public Player_ActionDelegate Player_PlayNextTrack;
            public Player_ActionDelegate Player_StartAutoDj;
            public Player_ActionDelegate Player_EndAutoDj;
            public Player_GetVolumeDelegate Player_GetVolume;
            public Player_SetVolumeDelegate Player_SetVolume;
            public Player_GetMuteDelegate Player_GetMute;
            public Player_SetMuteDelegate Player_SetMute;
            public Player_GetShuffleDelegate Player_GetShuffle;
            public Player_SetShuffleDelegate Player_SetShuffle;
            public Player_GetRepeatDelegate Player_GetRepeat;
            public Player_SetRepeatDelegate Player_SetRepeat;
            public Player_GetEqualiserEnabledDelegate Player_GetEqualiserEnabled;
            public Player_SetEqualiserEnabledDelegate Player_SetEqualiserEnabled;
            public Player_GetDspEnabledDelegate Player_GetDspEnabled;
            public Player_SetDspEnabledDelegate Player_SetDspEnabled;
            public Player_GetScrobbleEnabledDelegate Player_GetScrobbleEnabled;
            public Player_SetScrobbleEnabledDelegate Player_SetScrobbleEnabled;
            public NowPlaying_GetFileUrlDelegate NowPlaying_GetFileUrl;
            public NowPlaying_GetDurationDelegate NowPlaying_GetDuration;
            public NowPlaying_GetFilePropertyDelegate NowPlaying_GetFileProperty;
            public NowPlaying_GetFileTagDelegate NowPlaying_GetFileTag;
            public NowPlaying_GetLyricsDelegate NowPlaying_GetLyrics;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetArtwork;
            public NowPlayingList_ActionDelegate NowPlayingList_Clear;
            public Library_QueryFilesDelegate NowPlayingList_QueryFiles;
            public Library_QueryGetNextFileDelegate NowPlayingList_QueryGetNextFile;
            public NowPlayingList_FileActionDelegate NowPlayingList_PlayNow;
            public NowPlayingList_FileActionDelegate NowPlayingList_QueueNext;
            public NowPlayingList_FileActionDelegate NowPlayingList_QueueLast;
            public NowPlayingList_ActionDelegate NowPlayingList_PlayLibraryShuffled;
            public Playlist_QueryPlaylistsDelegate Playlist_QueryPlaylists;
            public Playlist_QueryGetNextPlaylistDelegate Playlist_QueryGetNextPlaylist;
            public Playlist_GetTypeDelegate Playlist_GetType;
            public Playlist_QueryFilesDelegate Playlist_QueryFiles;
            public Library_QueryGetNextFileDelegate Playlist_QueryGetNextFile;
            public MB_WindowHandleDelegate MB_GetWindowHandle;
            public MB_RefreshPanelsDelegate MB_RefreshPanels;
            public MB_SendNotificationDelegate MB_SendNotification;
            public MB_AddMenuItemDelegate MB_AddMenuItem;
            public Setting_GetFieldNameDelegate Setting_GetFieldName;
            [Obsolete("Use Library_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate Library_QueryGetAllFiles;
            [Obsolete("Use NowPlayingList_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate NowPlayingList_QueryGetAllFiles;
            [Obsolete("Use Playlist_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate Playlist_QueryGetAllFiles;
            public MB_CreateBackgroundTaskDelegate MB_CreateBackgroundTask;
            public MB_SetBackgroundTaskMessageDelegate MB_SetBackgroundTaskMessage;
            public MB_RegisterCommandDelegate MB_RegisterCommand;
            public Setting_GetDefaultFontDelegate Setting_GetDefaultFont;
            public Player_GetShowTimeRemainingDelegate Player_GetShowTimeRemaining;
            public NowPlayingList_GetCurrentIndexDelegate NowPlayingList_GetCurrentIndex;
            public NowPlayingList_GetFileUrlDelegate NowPlayingList_GetListFileUrl;
            public NowPlayingList_GetFilePropertyDelegate NowPlayingList_GetFileProperty;
            public NowPlayingList_GetFileTagDelegate NowPlayingList_GetFileTag;
            public NowPlaying_GetSpectrumDataDelegate NowPlaying_GetSpectrumData;
            public NowPlaying_GetSoundGraphDelegate NowPlaying_GetSoundGraph;
            public MB_GetPanelBoundsDelegate MB_GetPanelBounds;
            public MB_AddPanelDelegate MB_AddPanel;
            public MB_RemovePanelDelegate MB_RemovePanel;
            public MB_GetLocalisationDelegate MB_GetLocalisation;
            public NowPlayingList_IsAnyPriorTracksDelegate NowPlayingList_IsAnyPriorTracks;
            public NowPlayingList_IsAnyFollowingTracksDelegate NowPlayingList_IsAnyFollowingTracks;
            public Player_ShowEqualiserDelegate Player_ShowEqualiser;
            public Player_GetAutoDjEnabledDelegate Player_GetAutoDjEnabled;
            public Player_GetStopAfterCurrentEnabledDelegate Player_GetStopAfterCurrentEnabled;
            public Player_GetCrossfadeDelegate Player_GetCrossfade;
            public Player_SetCrossfadeDelegate Player_SetCrossfade;
            public Player_GetReplayGainModeDelegate Player_GetReplayGainMode;
            public Player_SetReplayGainModeDelegate Player_SetReplayGainMode;
            public Player_QueueRandomTracksDelegate Player_QueueRandomTracks;
            public Setting_GetDataTypeDelegate Setting_GetDataType;
            public NowPlayingList_GetNextIndexDelegate NowPlayingList_GetNextIndex;
            public NowPlaying_GetArtistPictureDelegate NowPlaying_GetArtistPicture;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetDownloadedArtwork;
            // api version 16
            public MB_ShowNowPlayingAssistantDelegate MB_ShowNowPlayingAssistant;
            // api version 17
            public NowPlaying_GetLyricsDelegate NowPlaying_GetDownloadedLyrics;
            // api version 18
            public Player_GetShowRatingTrackDelegate Player_GetShowRatingTrack;
            public Player_GetShowRatingLoveDelegate Player_GetShowRatingLove;
            // api version 19
            public MB_CreateParameterisedBackgroundTaskDelegate MB_CreateParameterisedBackgroundTask;
            public Setting_GetLastFmUserIdDelegate Setting_GetLastFmUserId;
            public Playlist_GetNameDelegate Playlist_GetName;
            public Playlist_CreatePlaylistDelegate Playlist_CreatePlaylist;
            public Playlist_SetFilesDelegate Playlist_SetFiles;
            public Library_QuerySimilarArtistsDelegate Library_QuerySimilarArtists;
            public Library_QueryLookupTableDelegate Library_QueryLookupTable;
            public Library_QueryGetLookupTableValueDelegate Library_QueryGetLookupTableValue;
            public NowPlayingList_FilesActionDelegate NowPlayingList_QueueFilesNext;
            public NowPlayingList_FilesActionDelegate NowPlayingList_QueueFilesLast;
            // api version 20
            public Setting_GetWebProxyDelegate Setting_GetWebProxy;
            // api version 21
            public NowPlayingList_RemoveAtDelegate NowPlayingList_RemoveAt;
            // api version 22
            public Playlist_RemoveAtDelegate Playlist_RemoveAt;
            // api version 23
            public MB_SetPanelScrollableAreaDelegate MB_SetPanelScrollableArea;
            // api version 24
            public MB_InvokeCommandDelegate MB_InvokeCommand;
            public MB_OpenFilterInTabDelegate MB_OpenFilterInTab;
            // api version 25
            public MB_SetWindowSizeDelegate MB_SetWindowSize;
            public Library_GetArtistPictureDelegate Library_GetArtistPicture;
            public Pending_GetFileUrlDelegate Pending_GetFileUrl;
            public Pending_GetFilePropertyDelegate Pending_GetFileProperty;
            public Pending_GetFileTagDelegate Pending_GetFileTag;
            // api version 26
            public Player_GetButtonEnabledDelegate Player_GetButtonEnabled;
            // api version 27
            public NowPlayingList_MoveFilesDelegate NowPlayingList_MoveFiles;
            // api version 28
            public Library_GetArtworkDelegate Library_GetArtworkUrl;
            public Library_GetArtistPictureThumbDelegate Library_GetArtistPictureThumb;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetArtworkUrl;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetDownloadedArtworkUrl;
            public NowPlaying_GetArtistPictureThumbDelegate NowPlaying_GetArtistPictureThumb;
            // api version 29
            public Playlist_IsInListDelegate Playlist_IsInList;
            // api version 30
            public Library_GetArtistPictureUrlsDelegate Library_GetArtistPictureUrls;
            public NowPlaying_GetArtistPictureUrlsDelegate NowPlaying_GetArtistPictureUrls;
            // api version 31
            public Playlist_AddFilesDelegate Playlist_AppendFiles;
            // api version 32
            public Sync_FileStartDelegate Sync_FileStart;
            public Sync_FileEndDelegate Sync_FileEnd;
            // api version 33
            public Library_QueryFilesExDelegate Library_QueryFilesEx;
            public Library_QueryFilesExDelegate NowPlayingList_QueryFilesEx;
            public Playlist_QueryFilesExDelegate Playlist_QueryFilesEx;
            public Playlist_MoveFilesDelegate Playlist_MoveFiles;
            public Playlist_PlayNowDelegate Playlist_PlayNow;
            public NowPlaying_IsSoundtrackDelegate NowPlaying_IsSoundtrack;
            public NowPlaying_GetArtistPictureUrlsDelegate NowPlaying_GetSoundtrackPictureUrls;
            public Library_GetDevicePersistentIdDelegate Library_GetDevicePersistentId;
            public Library_SetDevicePersistentIdDelegate Library_SetDevicePersistentId;
            public Library_FindDevicePersistentIdDelegate Library_FindDevicePersistentId;
            public Setting_GetValueDelegate Setting_GetValue;
            public Library_AddFileToLibraryDelegate Library_AddFileToLibrary;
            public Playlist_DeletePlaylistDelegate Playlist_DeletePlaylist;
            public Library_GetSyncDeltaDelegate Library_GetSyncDelta;
            // api version 35
            public Library_GetFileTagsDelegate Library_GetFileTags;
            public NowPlaying_GetFileTagsDelegate NowPlaying_GetFileTags;
            public NowPlayingList_GetFileTagsDelegate NowPlayingList_GetFileTags;
            // api version 43
            public MB_AddTreeNodeDelegate MB_AddTreeNode;
            public MB_DownloadFileDelegate MB_DownloadFile;
            // api version 47
            public Setting_GetFileConvertCommandLineDelegate Setting_GetFileConvertCommandLine;
            public Player_OpenStreamHandleDelegate Player_OpenStreamHandle;
            public Player_UpdatePlayStatisticsDelegate Player_UpdatePlayStatistics;
            public Library_GetArtworkExDelegate Library_GetArtworkEx;
            public Library_SetArtworkExDelegate Library_SetArtworkEx;
            public MB_GetVisualiserInformationDelegate MB_GetVisualiserInformation;
            public MB_ShowVisualiserDelegate MB_ShowVisualiser;
            public MB_GetPluginViewInformationDelegate MB_GetPluginViewInformation;
            public MB_ShowPluginViewDelegate MB_ShowPluginView;
            public Player_GetOutputDevicesDelegate Player_GetOutputDevices;
            public Player_SetOutputDeviceDelegate Player_SetOutputDevice;
            // api version 48
            public MB_UninistallPluginDelegate MB_UninstallPlugin;
            // api version 50
            public Player_ActionDelegate Player_PlayPreviousAlbum;
            public Player_ActionDelegate Player_PlayNextAlbum;
            // api version 51
            public Podcasts_QuerySubscriptionsDelegate Podcasts_QuerySubscriptions;
            public Podcasts_GetSubscriptionDelegate Podcasts_GetSubscription;
            public Podcasts_GetSubscriptionArtworkDelegate Podcasts_GetSubscriptionArtwork;
            public Podcasts_GetSubscriptionEpisodesDelegate Podcasts_GetSubscriptionEpisodes;
            public Podcasts_GetSubscriptionEpisodeDelegate Podcasts_GetSubscriptionEpisode;
            // api version 52
            public NowPlaying_GetSoundGraphExDelegate NowPlaying_GetSoundGraphEx;
            // api version 53
            public Sync_FileStartDelegate Sync_FileDeleteStart;
            public Sync_FileEndDelegate Sync_FileDeleteEnd;
            // api version 55
            public MB_EvaluateDelegate MB_Evaluate;
            // api version 57
            public Library_GetNoArtworkDelegate Library_GetNoArtworkUrl;
            // api version 58
            public NowPlaying_GetPeakDelegate NowPlaying_GetPeak;
        }

        public enum MusicBeeVersion
        {
            v2_0 = 0,
            v2_1 = 1,
            v2_2 = 2,
            v2_3 = 3,
            v2_4 = 4,
            v2_5 = 5,
            v3_0 = 6,
            v3_1 = 7,
			v3_4 = 8,
            v3_4_1 = 9,
            v3_5 = 10,
            v3_6 = 11
        }

        public enum PluginType
        {
            Unknown = 0,
            General = 1,
            LyricsRetrieval = 2,
            ArtworkRetrieval = 3,
            PanelView = 4,
            DataStream = 5,
            InstantMessenger = 6,
            Storage = 7,
            VideoPlayer = 8,
            DSP = 9,
            TagRetrieval = 10,
            TagOrArtworkRetrieval = 11,
            Upnp = 12,
            WebBrowser = 13
        }

        [StructLayout(LayoutKind.Sequential)]
        public class PluginInfo
        {
            public short PluginInfoVersion;
            public PluginType Type;
            public string Name;
            public string Description;
            public string Author;
            public string TargetApplication;
            public short VersionMajor;
            public short VersionMinor;
            public short Revision;
            public short MinInterfaceVersion;
            public short MinApiRevision;
            public ReceiveNotificationFlags ReceiveNotifications;
            public int ConfigurationPanelHeight;
        }

        [Flags()]
        public enum ReceiveNotificationFlags
        {
            StartupOnly = 0x0,
            PlayerEvents = 0x1,
            DataStreamEvents = 0x2,
            TagEvents = 0x04,
            DownloadEvents = 0x08
        }

        public enum NotificationType
        {
            PluginStartup = 0,          // notification sent after successful initialisation for an enabled plugin
            TrackChanging = 16,
            TrackChanged = 1,
            PlayStateChanged = 2,
            AutoDjStarted = 3,
            AutoDjStopped = 4,
            VolumeMuteChanged = 5,
            VolumeLevelChanged = 6,
            [Obsolete("Use PlayingTracksChanged")] NowPlayingListChanged = 7,
            NowPlayingListEnded = 18,
            NowPlayingArtworkReady = 8,
            NowPlayingLyricsReady = 9,
            TagsChanging = 10,
            TagsChanged = 11,
            RatingChanging = 15,
            RatingChanged = 12,
            PlayCountersChanged = 13,
            ScreenSaverActivating = 14,
            ShutdownStarted = 17,
            EmbedInPanel = 19,
            PlayerRepeatChanged = 20,
            PlayerShuffleChanged = 21,
            PlayerEqualiserOnOffChanged = 22,
            PlayerScrobbleChanged = 23,
            ReplayGainChanged = 24,
            FileDeleting = 25,
            FileDeleted = 26,
            ApplicationWindowChanged = 27,
            StopAfterCurrentChanged = 28,
            LibrarySwitched = 29,
            FileAddedToLibrary = 30,
            FileAddedToInbox = 31,
            SynchCompleted = 32,
            DownloadCompleted = 33,
            MusicBeeStarted = 34,
            PlayingTracksChanged = 35,
            PlayingTracksQueueChanged = 36,
			PlaylistCreated = 37,
			PlaylistUpdated = 38,
			PlaylistDeleted = 39,
            PlaylistMoved = 40,
            SelectedFileChanged = 41,
            SelectedNodeChanged = 42,
            SelectedFilterChanged = 43,
            FileRemovedFromLibrary = 44,
            FileRemovedFromInbox = 45,
            FileRenamed = 46,
			TaskAbortClicked = 47,
			TempoChanged = 48
        }

        public enum PluginCloseReason
        {
            MusicBeeClosing = 1,
            UserDisabled = 2,
            StopNoUnload = 3
        }

        public enum CallbackType
        {
            SettingsUpdated = 1,
            StorageReady = 2,
            StorageFailed = 3,
            FilesRetrievedChanged = 4,
            FilesRetrievedNoChange = 5,
            FilesRetrievedFail = 6,
            LyricsDownloaded = 7,
            StorageEject = 8,
            SuspendPlayCounters = 9,
            ResumePlayCounters = 10,
            EnablePlugin = 11,
            DisablePlugin = 12,
            RenderingDevicesChanged = 13,
            FullscreenOn = 14,
            FullscreenOff = 15
        }

        public enum FilePropertyType
        {
            Url = 2,
            Kind = 4,
            Format = 5,
            Size = 7,
            Channels = 8,
            SampleRate = 9,
            Bitrate = 10,
			Bitdepth = 183,
            DateModified = 11,
            DateAdded = 12,
            LastPlayed = 13,
            PlayCount = 14,
            SkipCount = 15,
            Duration = 16,
            Status = 21,
            NowPlayingListIndex = 78,  // only has meaning when called from NowPlayingList_* commands
            ReplayGainTrack = 94,
            ReplayGainAlbum = 95
        }

        public enum MetaDataType
        {
            TrackTitle = 65,
            Album = 30,
			AlbumUniqueId = 108,
            AlbumArtist = 31,        // displayed album artist
            AlbumArtistRaw = 34,     // stored album artist
            Artist = 32,             // displayed artist
            MultiArtist = 33,        // individual artists, separated by a null char
			PrimaryArtist = 19,      // first artist from multi-artist tagged file, otherwise displayed artist
            Artists = 144,
            ArtistsWithArtistRole = 145,
            ArtistsWithPerformerRole = 146,
            ArtistsWithGuestRole = 147,
            ArtistsWithRemixerRole = 148,
            Artwork = 40,
            BeatsPerMin = 41,
            Composer = 43,           // displayed composer
            MultiComposer = 89,      // individual composers, separated by a null char
            Comment = 44,
            Conductor = 45,
            Custom1 = 46,
            Custom2 = 47,
            Custom3 = 48,
            Custom4 = 49,
            Custom5 = 50,
            Custom6 = 96,
            Custom7 = 97,
            Custom8 = 98,
            Custom9 = 99,
            Custom10 = 128,
            Custom11 = 129,
            Custom12 = 130,
            Custom13 = 131,
            Custom14 = 132,
            Custom15 = 133,
            Custom16 = 134,
            Custom17 = 213,
            Custom18 = 214,
            Custom19 = 215,
            Custom20 = 216,
			Decade = 105,
            DiscNo = 52,
            DiscCount = 54,
            Encoder = 55,
            Genre = 59,
            Genres = 143,
            GenreCategory = 60,
            Grouping = 61,
            Keywords = 84,
            HasLyrics = 63,
            Lyricist = 62,
            Lyrics = 114,
            Mood = 64,
            Occasion = 66,
            Origin = 67,
            Publisher = 73,
            Quality = 74,
            Rating = 75,
            RatingLove = 76,
            RatingAlbum = 104,
            Tempo = 85,
            TrackNo = 86,
            TrackCount = 87,
            Virtual1 = 109,
            Virtual2 = 110,
            Virtual3 = 111,
            Virtual4 = 112,
            Virtual5 = 113,
            Virtual6 = 122,
            Virtual7 = 123,
            Virtual8 = 124,
            Virtual9 = 125,
            Virtual10 = 135,
            Virtual11 = 136,
            Virtual12 = 137,
            Virtual13 = 138,
            Virtual14 = 139,
            Virtual15 = 140,
            Virtual16 = 141,
            Virtual17 = 149,
            Virtual18 = 150,
            Virtual19 = 151,
            Virtual20 = 152,
            Virtual21 = 153,
            Virtual22 = 154,
            Virtual23 = 155,
            Virtual24 = 156,
            Virtual25 = 157,
			Virtual26 = 185,
			Virtual27 = 186,
			Virtual28 = 187,
			Virtual29 = 188,
			Virtual30 = 189,
			Virtual31 = 190,
			Virtual32 = 191,
			Virtual33 = 194,
			Virtual34 = 195,
			Virtual35 = 196,
			Virtual36 = 197,
			Virtual37 = 198,
			Virtual38 = 199,
			Virtual39 = 200,
			Virtual40 = 201,
			Virtual41 = 202,
			Virtual42 = 203,
			Virtual43 = 204,
			Virtual44 = 205,
			Virtual45 = 206,
			Virtual46 = 207,
			Virtual47 = 208,
			Virtual48 = 209,
			Virtual49 = 210,
			Virtual50 = 211,
            Year = 88,
			YearOnly = 35,
            SortTitle = 163,
            SortAlbum = 164,
            SortAlbumArtist = 165,
            SortArtist = 166,
            SortComposer = 167,
            Work = 168,
            MovementName = 169,
            MovementNo = 170,
            MovementCount = 171,
            ShowMovement = 172,
            Language = 173,
            OriginalArtist = 174,
            OriginalYear = 175,
            OriginalTitle = 177,
			InstrumentsPerformers = 182
        }

        public enum FileCodec
        {
            Unknown = -1,
            Mp3 = 1,
            Aac = 2,
            Flac = 3,
            Ogg = 4,
            WavPack = 5,
            Wma = 6,
            Tak = 7,
            Mpc = 8,
            Wave = 9,
            Asx = 10,
            Alac = 11,
            Aiff = 12,
            Pcm = 13,
            Opus = 15,
            Spx = 16,
            Dsd = 17,
            AacNoContainer = 18
        }

        public enum EncodeQuality
        {
            SmallSize = 1,
            Portable = 2,
            HighQuality = 3,
            Archiving = 4
        }

        [Flags()]
        public enum LibraryCategory
        {
            Music = 0,
            Audiobook = 1,
            Video = 2,
            Inbox = 4
        }

        public enum DeviceIdType
        {
            MusicBeeNativeId = 0,
            GooglePlay = 1,
            AppleDevice = 2,
            GooglePlay2 = 3,
            AppleDevice2 = 4,
			WebDrivePluginOneDrive = 5,
			WebDrivePluginGoogleDrive = 6,
			WebDrivePluginDropBox = 7
        }

        public enum DataType
        {
            String = 0,
            Number = 1,
            DateTime = 2,
            Rating = 3
        }

        public enum SettingId
        {
            CompactPlayerFlickrEnabled = 1,
            FileTaggingPreserveModificationTime = 2,
            LastDownloadFolder = 3,
            ArtistGenresOnly = 4,
            IgnoreNamePrefixes = 5,
            IgnoreNameChars = 6,
            PlayCountTriggerPercent = 7,
            PlayCountTriggerSeconds = 8,
            SkipCountTriggerPercent = 9,
            SkipCountTriggerSeconds = 10,
            CustomWebLinkName1 = 11,
            CustomWebLinkName2 = 12,
            CustomWebLinkName3 = 13,
            CustomWebLinkName4 = 14,
            CustomWebLinkName5 = 15,
            CustomWebLinkName6 = 16,
            CustomWebLinkName7 = 29,
            CustomWebLinkName8 = 30,
            CustomWebLinkName9 = 31,
            CustomWebLinkName10 = 32,
            CustomWebLink1 = 17,
            CustomWebLink2 = 18,
            CustomWebLink3 = 19,
            CustomWebLink4 = 20,
            CustomWebLink5 = 21,
            CustomWebLink6 = 22,
            CustomWebLink7 = 33,
            CustomWebLink8 = 34,
            CustomWebLink9 = 35,
            CustomWebLink10 = 36,
            CustomWebLinkNowPlaying1 = 23,
            CustomWebLinkNowPlaying2 = 24,
            CustomWebLinkNowPlaying3 = 25,
            CustomWebLinkNowPlaying4 = 26,
            CustomWebLinkNowPlaying5 = 27,
            CustomWebLinkNowPlaying6 = 28,
            CustomWebLinkNowPlaying7 = 37,
            CustomWebLinkNowPlaying8 = 38,
            CustomWebLinkNowPlaying9 = 39,
            CustomWebLinkNowPlaying10 = 40
        }

        public enum ComparisonType
        {
            Is = 0,
            IsNot = 1,
            Contains = 4,
            DoesNotContain = 5,
            StartsWith = 6,
            EndsWith = 7,
            IsSimilar = 20
        }

        public enum LyricsType
        {
            NotSpecified = 0,
            Synchronised = 1,
            UnSynchronised = 2
        }

        public enum PlayState
        {
            Undefined = 0,
            Loading = 1,
            Playing = 3,
            Paused = 6,
            Stopped = 7
        }

        public enum RepeatMode
        {
            None = 0,
            All = 1,
            One = 2
        }

        public enum PlayButtonType
        {
            PreviousTrack = 0,
            PlayPause = 1,
            NextTrack = 2,
            Stop = 3
        }

        public enum PlaylistFormat
        {
            Unknown = 0,
            M3u = 1,
            Xspf = 2,
            Asx = 3,
            Wpl = 4,
            Pls = 5,
            Auto = 7,
            M3uAscii = 8,
            AsxFile = 9,
            Radio = 10,
            M3uExtended = 11,
            Mbp = 12
        }

        public enum SkinElement
        {
            SkinSubPanel = 0,
			SkinButton = 2,
            SkinInputControl = 7,
			SkinInputScrollBar = 8,
            SkinInputPanel = 10,
            SkinInputPanelLabel = 14,
            SkinElementPanel = 15,
            SkinTrackDetailsPanel = 16,
            SkinArtworkPanel = 17,
            SkinTrackAndArtistPanel = -1
        }

        public enum ElementState
        {
            ElementStateDefault = 0,
			ElementStateLowLight = 1,
            ElementStateHighlight = 2,
            ElementStateDisabled = 3,
            ElementStateModified = 4
        }

        public enum ElementComponent
        {
            ComponentBorder = 0,
            ComponentBackground = 1,
            ComponentForeground = 3
        }

        public enum PluginPanelDock
        {
            ApplicationWindow = 0,
            TrackAndArtistPanel = 1,
            TextBox = 3,
            ComboBox = 4,
            MainPanel = 5,
            TabControl = 6,
            Button = 7
        }


        public enum ReplayGainMode
        {
            Off = 0,
            Track = 1,
            Album = 2,
            Smart = 3
        }
        
        public enum PlayStatisticType
        {
            NoChange = 0,
            IncreasePlayCount = 1,
            IncreaseSkipCount = 2
        }

        public enum Command
        {
            NavigateTo = 1,
			BanPicture = 6
        }
        
        public enum DownloadTarget
        {
            Inbox = 0,
            MusicLibrary = 1,
            SpecificFolder = 3
        }

        [Flags()]
        public enum PictureLocations: byte
        {
            None = 0,
            EmbedInFile = 1,
            LinkToOrganisedCopy = 2,
            LinkToSource = 4,
            FolderThumb = 8
        }

        public enum WindowState
        {
            Off = -1,
            Normal = 0,
            Fullscreen = 1,
            Desktop = 2
        }

        public enum SubscriptionMetaDataType
        {
            Id = 0,
            Title = 1,
            Grouping = 2,
            Genre = 3,
            Description = 4,
            DounloadedCount = 5
        }

        public enum EpisodeMetaDataType
        {
            Id = 0,
            Title = 1,
            DateTime = 2,
            Description = 3,
            Duration = 4,
            IsDownloaded = 5,
            HasBeenPlayed = 6
        }

        public delegate void MB_ReleaseStringDelegate(string p1);
        public delegate void MB_TraceDelegate(string p1);
        public delegate IntPtr MB_WindowHandleDelegate();
        public delegate void MB_RefreshPanelsDelegate();
        public delegate void MB_SendNotificationDelegate(CallbackType type);
        public delegate System.Windows.Forms.ToolStripItem MB_AddMenuItemDelegate(string menuPath, string hotkeyDescription, EventHandler handler);
        public delegate bool MB_AddTreeNodeDelegate(string treePath, string name, System.Drawing.Bitmap icon, EventHandler openHandler, EventHandler closeHandler);
        public delegate void MB_RegisterCommandDelegate(string command, EventHandler handler);
        public delegate void MB_CreateBackgroundTaskDelegate(System.Threading.ThreadStart taskCallback, System.Windows.Forms.Form owner);
        public delegate void MB_CreateParameterisedBackgroundTaskDelegate(System.Threading.ParameterizedThreadStart taskCallback, object parameters, System.Windows.Forms.Form owner);
        public delegate void MB_SetBackgroundTaskMessageDelegate(string message);
        public delegate System.Drawing.Rectangle MB_GetPanelBoundsDelegate(PluginPanelDock dock);
        public delegate bool MB_SetPanelScrollableAreaDelegate(System.Windows.Forms.Control panel, System.Drawing.Size scrollArea, bool alwaysShowScrollBar);
        public delegate System.Windows.Forms.Control MB_AddPanelDelegate(System.Windows.Forms.Control panel, PluginPanelDock dock);
        public delegate void MB_RemovePanelDelegate(System.Windows.Forms.Control panel);
        public delegate string MB_GetLocalisationDelegate(string id, string defaultText);
        public delegate bool MB_ShowNowPlayingAssistantDelegate();
        public delegate bool MB_InvokeCommandDelegate(Command command, object parameter);
        public delegate bool MB_OpenFilterInTabDelegate(MetaDataType field1, ComparisonType comparison1, string value1, MetaDataType field2, ComparisonType comparison2, string value2);
        public delegate bool MB_SetWindowSizeDelegate(int width, int height);
        public delegate bool MB_DownloadFileDelegate(string url, DownloadTarget target, string targetFolder, bool cancelDownload);
        public delegate bool MB_GetVisualiserInformationDelegate(out string[] visualiserNames, out string defaultVisualiserName, out WindowState defaultState, out WindowState currentState);
        public delegate bool MB_ShowVisualiserDelegate(string visualiserName, WindowState state);
        public delegate bool MB_GetPluginViewInformationDelegate(string pluginFilename, out string[] viewNames, out string defaultViewName, out WindowState defaultState, out WindowState currentState);
        public delegate bool MB_ShowPluginViewDelegate(string pluginFilename, string viewName, WindowState state);
        public delegate bool MB_UninistallPluginDelegate(string pluginFilename, string password);
        public delegate string MB_EvaluateDelegate(string expression, string sourceFileUrl);
        public delegate string Setting_GetFieldNameDelegate(MetaDataType field);
        public delegate string Setting_GetPersistentStoragePathDelegate();
        public delegate string Setting_GetSkinDelegate();
        public delegate int Setting_GetSkinElementColourDelegate(SkinElement element, ElementState state, ElementComponent component);
        public delegate bool Setting_IsWindowBordersSkinnedDelegate();
        public delegate System.Drawing.Font Setting_GetDefaultFontDelegate();
        public delegate DataType Setting_GetDataTypeDelegate(MetaDataType field);
        public delegate string Setting_GetLastFmUserIdDelegate();
        public delegate string Setting_GetWebProxyDelegate();
        public delegate bool Setting_GetValueDelegate(SettingId settingId, out object value);
        public delegate string Setting_GetFileConvertCommandLineDelegate(FileCodec codec, EncodeQuality encodeQuality);
        public delegate string Library_GetFilePropertyDelegate(string sourceFileUrl, FilePropertyType type);
        public delegate string Library_GetFileTagDelegate(string sourceFileUrl, MetaDataType field);
        public delegate bool Library_GetFileTagsDelegate(string sourceFileUrl, MetaDataType[] fields, out string[] results);
        public delegate bool Library_SetFileTagDelegate(string sourceFileUrl, MetaDataType field, string value);
        public delegate string Library_GetDevicePersistentIdDelegate(string sourceFileUrl, DeviceIdType idType);
        public delegate bool Library_SetDevicePersistentIdDelegate(string sourceFileUrl, DeviceIdType idType, string value);
        public delegate bool Library_FindDevicePersistentIdDelegate(DeviceIdType idType, string[] ids, out string[] values);
        public delegate bool Library_CommitTagsToFileDelegate(string sourceFileUrl);
        public delegate string Library_AddFileToLibraryDelegate(string sourceFileUrl, LibraryCategory category);
        public delegate bool Library_GetSyncDeltaDelegate(string[] cachedFiles, DateTime updatedSince, LibraryCategory categories, out string[] newFiles, out string[] updatedFiles, out string[] deletedFiles);
        public delegate string Library_GetLyricsDelegate(string sourceFileUrl, LyricsType type);
        public delegate string Library_GetNoArtworkDelegate(int pictureType);
        public delegate string Library_GetArtworkDelegate(string sourceFileUrl, int index);
        public delegate bool Library_GetArtworkExDelegate(string sourceFileUrl, int index, bool retrievePictureData, out PictureLocations pictureLocations, out string pictureUrl, out byte[] imageData);
        public delegate bool Library_SetArtworkExDelegate(string sourceFileUrl, int index, byte[] imageData);
        public delegate string Library_GetArtistPictureDelegate(string artistName, int fadingPercent, int fadingColor);
        public delegate bool Library_GetArtistPictureUrlsDelegate(string artistName, bool localOnly, out string[] urls);
        public delegate string Library_GetArtistPictureThumbDelegate(string artistName);
        public delegate bool Library_QueryFilesDelegate(string query);
        public delegate string Library_QueryGetNextFileDelegate();
        public delegate string Library_QueryGetAllFilesDelegate();
        public delegate bool Library_QueryFilesExDelegate(string query, out string[] files);
        public delegate string Library_QuerySimilarArtistsDelegate(string artistName, double minimumArtistSimilarityRating);
        public delegate bool Library_QueryLookupTableDelegate(string keyTags, string valueTags, string query);
        public delegate string Library_QueryGetLookupTableValueDelegate(string key);
        public delegate int Player_GetPositionDelegate();
        public delegate bool Player_SetPositionDelegate(int position);
        public delegate PlayState Player_GetPlayStateDelegate();
        public delegate bool Player_GetButtonEnabledDelegate(PlayButtonType button);
        public delegate bool Player_ActionDelegate();
        public delegate int Player_QueueRandomTracksDelegate(int count);
        public delegate float Player_GetVolumeDelegate();
        public delegate bool Player_SetVolumeDelegate(float volume);
        public delegate bool Player_GetMuteDelegate();
        public delegate bool Player_SetMuteDelegate(bool mute);
        public delegate bool Player_GetShuffleDelegate();
        public delegate bool Player_SetShuffleDelegate(bool shuffle);
        public delegate RepeatMode Player_GetRepeatDelegate();
        public delegate bool Player_SetRepeatDelegate(RepeatMode repeat);
        public delegate bool Player_GetEqualiserEnabledDelegate();
        public delegate bool Player_SetEqualiserEnabledDelegate(bool enabled);
        public delegate bool Player_GetDspEnabledDelegate();
        public delegate bool Player_SetDspEnabledDelegate(bool enabled);
        public delegate bool Player_GetScrobbleEnabledDelegate();
        public delegate bool Player_SetScrobbleEnabledDelegate(bool enabled);
        public delegate bool Player_GetShowTimeRemainingDelegate();
        public delegate bool Player_GetShowRatingTrackDelegate();
        public delegate bool Player_GetShowRatingLoveDelegate();
        public delegate bool Player_ShowEqualiserDelegate();
        public delegate bool Player_GetAutoDjEnabledDelegate();
        public delegate bool Player_GetStopAfterCurrentEnabledDelegate();
        public delegate bool Player_GetCrossfadeDelegate();
        public delegate bool Player_SetCrossfadeDelegate(bool crossfade);
        public delegate ReplayGainMode Player_GetReplayGainModeDelegate();
        public delegate bool Player_SetReplayGainModeDelegate(ReplayGainMode mode);
        public delegate int Player_OpenStreamHandleDelegate(string url, bool useMusicBeeSettings, bool enableDsp, ReplayGainMode gainType);
        public delegate bool Player_UpdatePlayStatisticsDelegate(string url, PlayStatisticType countType, bool disableScrobble);
        public delegate bool Player_GetOutputDevicesDelegate(out string[] deviceNames, out string activeDeviceName);
        public delegate bool Player_SetOutputDeviceDelegate(string deviceName);
        public delegate string NowPlaying_GetFileUrlDelegate();
        public delegate int NowPlaying_GetDurationDelegate();
        public delegate string NowPlaying_GetFilePropertyDelegate(FilePropertyType type);
        public delegate string NowPlaying_GetFileTagDelegate(MetaDataType field);
        public delegate bool NowPlaying_GetFileTagsDelegate(MetaDataType[] fields, out string[] results);
        public delegate string NowPlaying_GetLyricsDelegate();
        public delegate string NowPlaying_GetArtworkDelegate();
        public delegate string NowPlaying_GetArtistPictureDelegate(int fadingPercent);
        public delegate bool NowPlaying_GetArtistPictureUrlsDelegate(bool localOnly, out string[] urls);
        public delegate string NowPlaying_GetArtistPictureThumbDelegate();
        public delegate bool NowPlaying_IsSoundtrackDelegate();
        public delegate int NowPlaying_GetSpectrumDataDelegate(float[] fftData);
        public delegate bool NowPlaying_GetSoundGraphDelegate(float[] graphData);
        public delegate bool NowPlaying_GetSoundGraphExDelegate(float[] graphData, float[] peakData);
        public delegate bool NowPlaying_GetPeakDelegate(float[] peak, bool rms);
        public delegate int NowPlayingList_GetCurrentIndexDelegate();
        public delegate int NowPlayingList_GetNextIndexDelegate(int offset);
        public delegate bool NowPlayingList_IsAnyPriorTracksDelegate();
        public delegate bool NowPlayingList_IsAnyFollowingTracksDelegate();
        public delegate string NowPlayingList_GetFileUrlDelegate(int index);
        public delegate string NowPlayingList_GetFilePropertyDelegate(int index, FilePropertyType type);
        public delegate string NowPlayingList_GetFileTagDelegate(int index, MetaDataType field);
        public delegate bool NowPlayingList_GetFileTagsDelegate(int index, MetaDataType[] fields, out string[] results);
        public delegate bool NowPlayingList_ActionDelegate();
        public delegate bool NowPlayingList_FileActionDelegate(string sourceFileUrl);
        public delegate bool NowPlayingList_FilesActionDelegate(string[] sourceFileUrl);
        public delegate bool NowPlayingList_RemoveAtDelegate(int index);
        public delegate bool NowPlayingList_MoveFilesDelegate(int[] fromIndices, int toIndex);
        public delegate string Playlist_GetNameDelegate(string playlistUrl);
        public delegate PlaylistFormat Playlist_GetTypeDelegate(string playlistUrl);
        public delegate bool Playlist_QueryPlaylistsDelegate();
        public delegate string Playlist_QueryGetNextPlaylistDelegate();
        public delegate bool Playlist_IsInListDelegate(string playlistUrl, string filename);
        public delegate bool Playlist_QueryFilesDelegate(string playlistUrl);
        public delegate bool Playlist_QueryFilesExDelegate(string playlistUrl, out string[] filenames);
        public delegate string Playlist_CreatePlaylistDelegate(string folderName, string playlistName, string[] filenames);
        public delegate bool Playlist_DeletePlaylistDelegate(string playlistUrl);
        public delegate bool Playlist_SetFilesDelegate(string playlistUrl, string[] filenames);
        public delegate bool Playlist_AddFilesDelegate(string playlistUrl, string[] filenames);
        public delegate bool Playlist_RemoveAtDelegate(string playlistUrl, int index);
        public delegate bool Playlist_MoveFilesDelegate(string playlistUrl, int[] fromIndices, int toIndex);
        public delegate bool Playlist_PlayNowDelegate(string playlistUrl);
        public delegate string Pending_GetFileUrlDelegate();
        public delegate string Pending_GetFilePropertyDelegate(FilePropertyType field);
        public delegate string Pending_GetFileTagDelegate(MetaDataType field);
        public delegate bool Podcasts_QuerySubscriptionsDelegate(string query, out string[] ids);
        public delegate bool Podcasts_GetSubscriptionDelegate(string id, out string[] subscription);
        public delegate bool Podcasts_GetSubscriptionArtworkDelegate(string id, int index, out byte[] imageData);
        public delegate bool Podcasts_GetSubscriptionEpisodesDelegate(string id, out string[] urls);
        public delegate bool Podcasts_GetSubscriptionEpisodeDelegate(string id, int index, out string[] episode);
        public delegate string Sync_FileStartDelegate(string filename);
        public delegate void Sync_FileEndDelegate(string filename, bool success, string errorMessage);
        //public delegate bool FileList_ClearDelegate(Control panel);
        //public delegate bool FileList_AddFilesDelegate(Control panel, string[] urls);

        [System.Security.SuppressUnmanagedCodeSecurity()]
        [DllImport("kernel32.dll")]
        private static extern void CopyMemory(ref MusicBeeApiInterface mbApiInterface, IntPtr src, int length);
    };
}