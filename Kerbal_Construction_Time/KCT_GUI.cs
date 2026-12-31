using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Reflection;
using KSP.UI.Screens;
using ToolbarControl_NS;
using ClickThroughFix;
using MagiCore;
using KSP.Localization;

namespace KerbalConstructionTime
{
    public static partial class KCT_GUI
    {
        public static bool showMainGUI, showEditorGUI, showSOIAlert, showLaunchAlert, showTimeRemaining,
            showBuildList, showClearLaunch, showShipRoster, showCrewSelect, showSettings, showUpgradeWindow,
            showBLPlus, showNewPad, showRename, showDismantlePad, showFirstRun, showLaunchSiteSelector,
            showBuildPlansWindow, showAirlaunch;

        public static bool clicked = false;

        public static GUIDataSaver guiDataSaver = new GUIDataSaver();

        private static bool unlockEditor;

        private static Vector2 scrollPos, buildPlanScrollPos, VABMergeScroll, SPHMergeScroll;

        private static Rect iconPosition = new Rect(Screen.width / 4, Screen.height - 30, 50, 30);//110
        private static Rect mainWindowPosition = new Rect(Screen.width / 3.5f, Screen.height / 3.5f, 350, 200);
        public static Rect editorWindowPosition = new Rect(Screen.width / 3.5f, Screen.height / 3.5f, 275, 135);
        private static Rect SOIAlertPosition = new Rect(Screen.width / 3, Screen.height / 3, 250, 100);

        public static Rect centralWindowPosition = new Rect((Screen.width - 150) / 2, (Screen.height - 50) / 2, 150, 50);


        //private static Rect launchAlertPosition = new Rect((Screen.width-75)/2, (Screen.height-100)/2, 150, 100);
        public static Rect timeRemainingPosition = new Rect((Screen.width - 90) / 4, Screen.height - 85, 90, 55);
        public static Rect buildListWindowPosition = new Rect(Screen.width - 400, 40, 400, 1);
        private static Rect crewListWindowPosition = new Rect((Screen.width - 400) / 2, (Screen.height / 4), 400, 1);
        private static Rect settingsPosition = new Rect((3 * Screen.width / 8), (Screen.height / 4), 300, 1);
        private static Rect upgradePosition = new Rect((Screen.width - 450) / 2, (Screen.height / 4), 450, 1);
        private static Rect bLPlusPosition = new Rect(Screen.width - 500, 40, 100, 1);

        static Rect buildPlansWindowPosition = new Rect(Screen.width - 300, 40, 300, 1);
        public static GUISkin windowSkin;
        public static GUIStyle orangeText;

        private static bool isKSCLocked = false, isEditorLocked = false;

        public delegate bool boolDelegatePCMString(ProtoCrewMember pcm, string partName);
        public static boolDelegatePCMString AvailabilityChecker;
        public static bool UseAvailabilityChecker = false;


        private static List<GameScenes> validScenes = new List<GameScenes> { GameScenes.FLIGHT, GameScenes.EDITOR, GameScenes.SPACECENTER, GameScenes.TRACKSTATION };
        public static void SetGUIPositions()
        {
            // Follow the game's UI Scale setting: the windows are drawn with scaled copies of the skins
            if (KCT_UIScale.Sync())
                ResizeWindows();

            GUISkin oldSkin = GUI.skin;
            if (HighLogic.LoadedScene == GameScenes.SPACECENTER && windowSkin == null)
                windowSkin = GUI.skin;
            GUI.skin = KCT_UIScale.Skin(windowSkin);
            if (KCT_UIScale.SkinChanged(GUI.skin))
                ResetStyles();

            if (validScenes.Contains(HighLogic.LoadedScene)) //&& KCT_GameStates.settings.enabledForSave)//!(HighLogic.CurrentGame.Mode == Game.Modes.SANDBOX && !KCT_GameStates.settings.SandboxEnabled))
            {
                //Debug.Log("SetGUIPositions, KCT_Utilities.GetStockButtonTexturePath(): [" + KCT_Utilities.GetStockButtonTexturePath() +
                //    "], KCT_Utilities.GetButtonTexturePath(): [" + KCT_Utilities.GetButtonTexturePath() + "]"
                //);
                //KCT_GameStates.toolbarControl.SetTexture(KCT_Utilities.GetStockButtonTexturePath(), KCT_Utilities.GetButtonTexturePath());

                if (showSettings)
                    //settingsPosition = GUILayout.Window(KCT_WindowHelper.NextWindowId("DrawSettings"), settingsPosition, KCT_GUI.DrawSettings, "KCT Settings", HighLogic.Skin.window);
                    presetPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawPresetWindow"), presetPosition, KCT_GUI.DrawPresetWindow, LocalCache.str_Settings, KCT_UIScale.HighLogicSkin.window); // "KCT Settings"
                if (!KCT_PresetManager.Instance.ActivePreset.generalSettings.Enabled)
                    return;

                if (showMainGUI)
                    mainWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawMainGUI"), mainWindowPosition, KCT_GUI.DrawMainGUI, LocalCache.KCT, KCT_UIScale.HighLogicSkin.window); //"Kerbal Construction Time"
                if (showEditorGUI)
                    editorWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawEditorGUI"), editorWindowPosition, KCT_GUI.DrawEditorGUI, LocalCache.KCT, KCT_UIScale.HighLogicSkin.window); //"Kerbal Construction Time"
                if (showSOIAlert)
                    SOIAlertPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawSOIAlertWindow"), SOIAlertPosition, KCT_GUI.DrawSOIAlertWindow, LocalCache.str_SOI_windowTitle, KCT_UIScale.HighLogicSkin.window); // "SOI Change"
                if (showLaunchAlert)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawLaunchAlert"), centralWindowPosition, KCT_GUI.DrawLaunchAlert, "KCT", KCT_UIScale.HighLogicSkin.window);
                if (showBuildList)
                    buildListWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawBuildListWindow"), buildListWindowPosition, KCT_GUI.DrawBuildListWindow, LocalCache.str_BuildList, KCT_UIScale.HighLogicSkin.window); // "Build List"
                if (showClearLaunch)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawClearLaunch"), centralWindowPosition, KCT_GUI.DrawClearLaunch, LocalCache.str_SiteNotClear_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Launch site not clear!"
                if (showShipRoster)
                    crewListWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawShipRoster"), crewListWindowPosition, KCT_GUI.DrawShipRoster, LocalCache.str_SelectCrew_windowtitle, KCT_UIScale.HighLogicSkin.window); // "Select Crew"
                if (showCrewSelect)
                    crewListWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawCrewSelect"), crewListWindowPosition, KCT_GUI.DrawCrewSelect, LocalCache.str_SelectCrewLaunch_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Select Crew & Launch"
                if (showUpgradeWindow)
                    upgradePosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawUpgradeWindow"), upgradePosition, KCT_GUI.DrawUpgradeWindow, LocalCache.str_Upgrades_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Upgrades"
                if (showBLPlus)
                    bLPlusPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawBLPlusWindow"), bLPlusPosition, KCT_GUI.DrawBLPlusWindow, LocalCache.btn_Options_Wintitle, KCT_UIScale.HighLogicSkin.window); // "Options"
                if (showDismantlePad)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawDismantlePadWindow"), centralWindowPosition, KCT_GUI.DrawDismantlePadWindow, LocalCache.str_Dismantlepad_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Dismantle pad"
                if (showRename)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawRenameWindow"), centralWindowPosition, KCT_GUI.DrawRenameWindow, LocalCache.btn_Rename, KCT_UIScale.HighLogicSkin.window); // "Rename"
                if (showNewPad)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawNewPadWindow"), centralWindowPosition, KCT_GUI.DrawNewPadWindow, LocalCache.str_NewlaunchPad_windowTitle, KCT_UIScale.HighLogicSkin.window); // "New launch pad"
                if (showFirstRun)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawFirstRun"), centralWindowPosition, KCT_GUI.DrawFirstRun, LocalCache.KCT, KCT_UIScale.HighLogicSkin.window); //"Kerbal Construction Time"
                if (showPresetSaver)
                    presetNamingWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawPresetSaveWindow"), presetNamingWindowPosition, KCT_GUI.DrawPresetSaveWindow, LocalCache.str_PresetNameTitle, KCT_UIScale.HighLogicSkin.window); // "Save as New Preset"
                if (showLaunchSiteSelector)
                    centralWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawLaunchSiteChooser"), centralWindowPosition, DrawLaunchSiteChooser, LocalCache.str_SelectSite_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Select Site"

                if (showBuildPlansWindow)
                    buildPlansWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawBuildPlansWindow"), buildPlansWindowPosition, DrawBuildPlansWindow, LocalCache.str_BuildingPlansAndConstruction_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Building Plans & Construction"

                // both flags can be true when it's necessary to first show ClearLaunch and then Airlaunch right after that
                if (showAirlaunch && !showClearLaunch)
                    buildPlansWindowPosition = ClickThruBlocker.GUILayoutWindow(KCT_WindowHelper.NextWindowId("DrawAirlaunchWindow"), buildPlansWindowPosition, DrawAirlaunchWindow, LocalCache.str_Airlaunch_windowTitle, KCT_UIScale.HighLogicSkin.window); // "Airlaunch"

                if (unlockEditor)
                {
                    EditorLogic.fetch.Unlock("KCTGUILock");
                    unlockEditor = false;
                }

                if (HighLogic.LoadedSceneIsEditor)
                {
                    DoBuildPlansList();
                }

                //Disable KSC things when certain windows are shown.
                if (showFirstRun || showRename || showNewPad || showDismantlePad || showUpgradeWindow || showSettings || showCrewSelect || showShipRoster || showClearLaunch || showAirlaunch)
                {
                    if (!isKSCLocked)
                    {
                        InputLockManager.SetControlLock(ControlTypes.KSC_FACILITIES, "KCTKSCLock");
                        isKSCLocked = true;
                    }
                }
                else //if (!showBuildList)
                {
                    if (isKSCLocked)
                    {
                        InputLockManager.RemoveControlLock("KCTKSCLock");
                        isKSCLocked = false;
                    }
                }
                GUI.skin = oldSkin;
            }
        }

        /// <summary>
        /// The UI scale changed: carries every window over to the new scale.
        /// </summary>
        private static void ResizeWindows()
        {
            KCT_UIScale.Resize(ref mainWindowPosition);
            KCT_UIScale.Resize(ref editorWindowPosition);
            KCT_UIScale.Resize(ref SOIAlertPosition);
            KCT_UIScale.Resize(ref centralWindowPosition);
            KCT_UIScale.Resize(ref buildListWindowPosition);
            KCT_UIScale.Resize(ref crewListWindowPosition);
            KCT_UIScale.Resize(ref upgradePosition);
            KCT_UIScale.Resize(ref bLPlusPosition);
            KCT_UIScale.Resize(ref buildPlansWindowPosition);
            KCT_UIScale.Resize(ref presetPosition);
            KCT_UIScale.Resize(ref presetNamingWindowPosition);
        }

        /// <summary>
        /// The skin the windows are drawn with is another one (a different UI scale): the styles that are copies of
        /// its styles are made again.
        /// </summary>
        private static void ResetStyles()
        {
            InitBuildListVars();
            orangeText = null;
            cannotAffordStyle = null;
        }

        public static bool PrimarilyDisabled { get { return (KCT_PresetManager.PresetLoaded() && (!KCT_PresetManager.Instance.ActivePreset.generalSettings.Enabled || !KCT_PresetManager.Instance.ActivePreset.generalSettings.BuildTimes)); } }

        private static void CheckKSCLock()
        {
            //On mouseover code for build list inspired by Engineer's editor mousover code
            Vector2 mousePos = Input.mousePosition;
            mousePos.y = Screen.height - mousePos.y;
            if (HighLogic.LoadedScene == GameScenes.SPACECENTER && !isKSCLocked)
            {
                if ((showBuildList && buildListWindowPosition.Contains(mousePos)) || (showBLPlus && bLPlusPosition.Contains(mousePos)))
                {
                    InputLockManager.SetControlLock(ControlTypes.KSC_FACILITIES, "KCTKSCLock");
                    isKSCLocked = true;
                }
                //KCTDebug.Log("KSC Locked");
            }
            else if (HighLogic.LoadedScene == GameScenes.SPACECENTER && isKSCLocked)
            {
                if (!(showBuildList && buildListWindowPosition.Contains(mousePos)) && !(showBLPlus && bLPlusPosition.Contains(mousePos)))
                {
                    InputLockManager.RemoveControlLock("KCTKSCLock");
                    isKSCLocked = false;
                }
                //KCTDebug.Log("KSC UnLocked");
            }
        }

        private static void CheckEditorLock()
        {
            //On mouseover code for editor inspired by Engineer's editor mousover code
            Vector2 mousePos = Input.mousePosition;
            mousePos.y = Screen.height - mousePos.y;
            if ((showEditorGUI && editorWindowPosition.Contains(mousePos)) && !isEditorLocked)
            {
                EditorLogic.fetch.Lock(true, false, true, "KCTEditorMouseLock");
                isEditorLocked = true;
                //KCTDebug.Log("KSC Locked");
            }
            else if (!(showEditorGUI && editorWindowPosition.Contains(mousePos)) && isEditorLocked)
            {
                EditorLogic.fetch.Unlock("KCTEditorMouseLock");
                isEditorLocked = false;
                //KCTDebug.Log("KSC UnLocked");
            }
        }

        public static void ClickOff()
        {
            KCTDebug.Log("ClickOff");
            clicked = false;
            onClick();
        }

        public static void ClickOn()
        {
            KCTDebug.Log("ClickOn");
            clicked = true;
            onClick();
        }

        public static void ClickToggle()
        {
            KCTDebug.Log("ClickToggle");
            clicked = !clicked;
            onClick();
        }

        public static void onClick()
        {
            // clicked = !clicked;

            if (KCT_Events.instance.KCTButtonStockImportant)
                KCT_Events.instance.KCTButtonStockImportant = false;

            if (HighLogic.LoadedScene == GameScenes.FLIGHT && !PrimarilyDisabled)
            {
                //showMainGUI = !showMainGUI;
                buildListWindowPosition.height = 1;
                showBuildList = clicked;
                showBLPlus = false;
                //listWindow = -1;
                ResetBLWindow();
            }
            else if ((HighLogic.LoadedScene == GameScenes.EDITOR) && !PrimarilyDisabled)
            {
                editorWindowPosition.height = 1;
                showEditorGUI = clicked;
                KCT_GameStates.showWindows[1] = showEditorGUI;
            }
            else if ((HighLogic.LoadedScene == GameScenes.SPACECENTER || HighLogic.LoadedScene == GameScenes.TRACKSTATION) && !PrimarilyDisabled)
            {
                buildListWindowPosition.height = 1;
                showBuildList = clicked;

                showBuildPlansWindow = false;
                showBLPlus = false;
                //listWindow = -1;
                ResetBLWindow();
                KCT_GameStates.showWindows[0] = showBuildList;
            }

            if (showBuildList || /* showSettings || */ showEditorGUI)
            {
                KCT_GameStates.toolbarControl.SetTrue(false);
            }
            else
            {
                KCT_GameStates.toolbarControl.SetFalse(false);
            }
        }

        public static void onRightClick()
        {
            if (HighLogic.LoadedScene == GameScenes.SPACECENTER)
            {
                //Debug.Log("onRightClick, PrimarilyDisabled: " + PrimarilyDisabled + ", showFirstRun: " + showFirstRun);
                if (KCT_PresetManager.PresetLoaded() && !showFirstRun)
                {
                    if (!showSettings)
                    {
                        ShowSettings();
                    }
                    else
                    {
                        showSettings = false;
                    }
                }
            }
        }

        public static void hideAll()
        {
            showEditorGUI = false;
            showLaunchAlert = false;
            showMainGUI = false;
            showSOIAlert = false;
            showTimeRemaining = false;
            showBuildList = false;
            showClearLaunch = false;
            showShipRoster = false;
            showCrewSelect = false;
            showSettings = false;
            showUpgradeWindow = false;
            showBLPlus = false;
            showRename = false;
            showDismantlePad = false;
            showFirstRun = false;
            showPresetSaver = false;
            showLaunchSiteSelector = false;
            showAirlaunch = false;

            ResetBLWindow();
        }

        public static void DrawMainGUI(int windowID) //Deprecated to all hell now I think
        {
            //sets the layout for the GUI, which is pretty much just some debug stuff for me.
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical();
            //GUILayout.Label("#Parts", GUILayout.ExpandHeight(true));
            GUILayout.Label("Build Time (s)", GUILayout.ExpandHeight(true));
            GUILayout.Label("Build Time Remaining: ", GUILayout.ExpandHeight(true));
            GUILayout.Label("UT: ", GUILayout.ExpandHeight(true));
            if (GUILayout.Button("Warp until ready."))
            {
                KCT_GameStates.canWarp = true;
            }
            GUILayout.EndVertical();

            GUILayout.BeginVertical();

            GUILayout.Label(MagiCore.Utilities.GetFormattedTime(KCT_GameStates.UT).ToString(), GUILayout.ExpandHeight(true));
            if (GUILayout.Button("Stop warp"))
            {
                KCT_GameStates.canWarp = false;
                TimeWarp.SetRate(0, true);

            }
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();
            if (!Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2))
                GUI.DragWindow();
        }

        public static bool showInventory = false, useInventory = false, showMergeSelectionList = false;
        //private static string currentCategoryString = "NONE";
        //private static int currentCategoryInt = -1;
        public static string buildRateForDisplay;
        private static int rateIndexHolder = 0;
        public static Dictionary<string, int> PartsInUse = new Dictionary<string, int>();
        private static double finishedShipBP = -1;
        public static void DrawEditorGUI(int windowID)
        {
            if (EditorLogic.fetch == null)
            {
                return;
            }
            if (editorWindowPosition.width < KCT_UIScale.Px(275)) //the size keeps getting changed for some reason, so this will avoid that
            {
                editorWindowPosition.width = KCT_UIScale.Px(275);
                editorWindowPosition.height = 1;
            }
            GUILayout.BeginVertical();
            //GUILayout.Label("Current KSC: " + KCT_GameStates.ActiveKSC.KSCName);
            if (!KCT_GameStates.EditorShipEditingMode) //Build mode
            {
                double buildTime = KCT_GameStates.EditorBuildTime + KCT_GameStates.EditorIntegrationTime;
                KCT_BuildListVessel.ListType type = EditorLogic.fetch.launchSiteName == "LaunchPad" ? KCT_BuildListVessel.ListType.VAB : KCT_BuildListVessel.ListType.SPH;
                //GUILayout.Label("Total Build Points (BP):", GUILayout.ExpandHeight(true));
                //GUILayout.Label(Math.Round(buildTime, 2).ToString(), GUILayout.ExpandHeight(true));
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_KCT_BuildTimeAt + " "); // "Build Time at "
                if (buildRateForDisplay == null) buildRateForDisplay = KCT_Utilities.GetBuildRate(0, type, null).ToString();
                buildRateForDisplay = GUILayout.TextField(buildRateForDisplay, GUILayout.Width(KCT_UIScale.Px(75)));
                GUILayout.Label(" " + LocalCache.str_KCT_BuildPointPerSec); // " BP/s:"
                List<double> rates = new List<double>();
                if (type == KCT_BuildListVessel.ListType.VAB) rates = KCT_Utilities.BuildRatesVAB(null);
                else rates = KCT_Utilities.BuildRatesSPH(null);
                double bR;
                if (double.TryParse(buildRateForDisplay, out bR))
                {
                    if (GUILayout.Button("*", GUILayout.ExpandWidth(false)))
                    {
                        rateIndexHolder = (rateIndexHolder + 1) % rates.Count;
                        bR = rates[rateIndexHolder];
                        if (bR > 0)
                            buildRateForDisplay = bR.ToString();
                        else
                        {
                            rateIndexHolder = (rateIndexHolder + 1) % rates.Count;
                            bR = rates[rateIndexHolder];
                            buildRateForDisplay = bR.ToString();
                        }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Label(MagiCore.Utilities.GetFormattedTime(buildTime / bR));
                }
                else
                {
                    GUILayout.EndHorizontal();
                    GUILayout.Label(LocalCache.str_KCT_InvalidBuildRate); // "Invalid Build Rate"
                }

                if (KCT_GameStates.EditorRolloutTime > 0)
                {
                    bR = KCT_Utilities.GetVABBuildRateSum(KCT_GameStates.ActiveKSC);
                    GUILayout.Label(LocalCache.str_KCT_RolloutTime +  " " + MagiCore.Utilities.GetFormattedTime(KCT_GameStates.EditorRolloutTime / bR)); // Rollout Time:
                }

                if (KCT_GameStates.EditorIntegrationCosts > 0)
                    GUILayout.Label(LocalCache.str_KCT_IntegrationCost + " " + Math.Round(KCT_GameStates.EditorIntegrationCosts, 1)); // Integration Cost:

                if (KCT_GameStates.EditorRolloutCosts > 0)
                    GUILayout.Label(LocalCache.str_KCT_RolloutCost + " " + Math.Round(KCT_GameStates.EditorRolloutCosts, 1)); // Rollout Cost:

                //bool useHolder = useInventory;
                //useInventory = GUILayout.Toggle(useInventory, " Use parts from inventory?");
                //if (useInventory != useHolder) KCT_Utilities.RecalculateEditorBuildTime(EditorLogic.fetch.ship);

                if (!KCT_GameStates.settings.OverrideLaunchButton)
                {
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(LocalCache.btn_KCT_Build)) // "Build"
                    {
                        KCT_Utilities.AddVesselToBuildList();
                        //SwitchCurrentPartCategory();
                        KCT_Utilities.RecalculateEditorBuildTime(EditorLogic.fetch.ship);
                    }
                    GUILayout.EndHorizontal();
                }
                if (GUILayout.Button(LocalCache.btn_KCT_ShowOHide)) // "Show/Hide Build List"
                {
                    showBuildList = !showBuildList;
                }

                //if (GUILayout.Button("Part Inventory"))
                //{
                //    showInventory = !showInventory;
                //    editorWindowPosition.width = 275;
                //    editorWindowPosition.height = 135;
                //}
            }
            else //Edit mode
            {
                if (showInventory) //The part inventory is not shown in the editor mode
                {
                    showInventory = false;
                    editorWindowPosition.width = KCT_UIScale.Px(275);
                    editorWindowPosition.height = 1;
                }

                KCT_BuildListVessel ship = KCT_GameStates.editedVessel;
                if (finishedShipBP < 0 && ship.isFinished)
                {
                    // If ship is finished, then both build and integration times can be refreshed with newly calculated values
                    finishedShipBP = KCT_Utilities.GetBuildTime(ship.ExtractedPartNodes);
                    ship.buildPoints = finishedShipBP;
                    ship.integrationPoints = KCT_MathParsing.ParseIntegrationTimeFormula(ship);
                }

                double origBP = ship.isFinished ? finishedShipBP : ship.buildPoints;
                origBP += ship.integrationPoints;
                double buildTime = KCT_GameStates.EditorBuildTime + KCT_GameStates.EditorIntegrationTime;
                
                double progress;
                if (KCT_GameStates.mergedVessels.Count() == 0)
                {
                    if (ship.isFinished) progress = origBP;
                    else progress = ship.progress;
                }
                else
                {
                    double mergedCost = ship.effectiveCost;
                    foreach (KCT_BuildListVessel v in KCT_GameStates.mergedVessels)
                    {
                        mergedCost += v.effectiveCost;
                    }
                    origBP = progress = KCT_MathParsing.ParseIntegrationTimeFormula(ship, KCT_GameStates.mergedVessels) + KCT_Utilities.GetBuildTime(mergedCost);
                    progress *= (1 - KCT_PresetManager.Instance.ActivePreset.timeSettings.MergingTimePercent/100);
                }
                double difference = Math.Abs(buildTime - origBP);
                double newProgress = Math.Max(0, progress - (1.1 * difference));
                GUILayout.Label($"{LocalCache.str_KCT_OriginalBP} {Math.Max(0, Math.Round(100 * (progress / origBP), 2))}%"); // Original:
                GUILayout.Label($"{LocalCache.str_KCT_Edited} {Math.Round(100 * newProgress / buildTime, 2)}%"); // Edited:

                KCT_BuildListVessel.ListType type = EditorLogic.fetch.launchSiteName == "LaunchPad" ? KCT_BuildListVessel.ListType.VAB : KCT_BuildListVessel.ListType.SPH;
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_KCT_BuildTimeAt + " "); //"Build Time at " 
                if (buildRateForDisplay == null) buildRateForDisplay = KCT_Utilities.GetBuildRate(0, type, null).ToString();
                buildRateForDisplay = GUILayout.TextField(buildRateForDisplay, GUILayout.Width(KCT_UIScale.Px(75)));
                GUILayout.Label(" " + LocalCache.str_KCT_BuildPointPerSec); // BP/s:
                List<double> rates = new List<double>();
                if (ship.type == KCT_BuildListVessel.ListType.VAB) rates = KCT_Utilities.BuildRatesVAB(null);
                else rates = KCT_Utilities.BuildRatesSPH(null);
                double bR;
                if (double.TryParse(buildRateForDisplay, out bR))
                {
                    if (GUILayout.Button("*", GUILayout.ExpandWidth(false)))
                    {
                        rateIndexHolder = (rateIndexHolder + 1) % rates.Count;
                        bR = rates[rateIndexHolder];
                        buildRateForDisplay = bR.ToString();
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Label(MagiCore.Utilities.GetFormattedTime(Math.Abs(buildTime - newProgress) / bR));
                }
                else
                {
                    GUILayout.EndHorizontal();
                    GUILayout.Label(LocalCache.str_KCT_InvalidBuildRate); // "Invalid Build Rate"
                }

                GUILayout.BeginHorizontal();
                if (GUILayout.Button(LocalCache.btn_KCT_SaveEdits)) // "Save Edits"
                {
                    double usedShipsCost = ship.GetTotalCost();
                    foreach (KCT_BuildListVessel v in KCT_GameStates.mergedVessels)
                    {
                        usedShipsCost += v.GetTotalCost();
                        v.RemoveFromBuildList();
                    }

                    finishedShipBP = -1;
                    KCT_Utilities.AddFunds(usedShipsCost, TransactionReasons.VesselRollout);
                    KCT_BuildListVessel newShip = KCT_Utilities.AddVesselToBuildList();
                    if (newShip == null)
                    {
                        KCT_Utilities.SpendFunds(usedShipsCost, TransactionReasons.VesselRollout);
                        return;
                    }

                    ship.RemoveFromBuildList();
                    newShip.progress = newProgress;
                    newShip.rushBuildClicks = ship.rushBuildClicks;
                    KCTDebug.Log("Finished? " + ship.isFinished);
                    if (ship.isFinished)
                        newShip.cannotEarnScience = true;

                    GamePersistence.SaveGame("persistent", HighLogic.SaveFolder, SaveMode.OVERWRITE);

                    KCT_GameStates.EditorShipEditingMode = false;

                    InputLockManager.RemoveControlLock("KCTEditExit");
                    InputLockManager.RemoveControlLock("KCTEditLoad");
                    InputLockManager.RemoveControlLock("KCTEditNew");
                    InputLockManager.RemoveControlLock("KCTEditLaunch");
                    EditorLogic.fetch.Unlock("KCTEditorMouseLock");
                    KCTDebug.Log("Edits saved.");

                    KCT_GameStates.mergedVessels = new List<KCT_BuildListVessel>();

                    HighLogic.LoadScene(GameScenes.SPACECENTER);
                }
                if (GUILayout.Button(LocalCache.btn_KCT_CancelEdits)) // "Cancel Edits"
                {
                    KCTDebug.Log("Edits cancelled.");
                    finishedShipBP = -1;
                    KCT_GameStates.EditorShipEditingMode = false;

                    InputLockManager.RemoveControlLock("KCTEditExit");
                    InputLockManager.RemoveControlLock("KCTEditLoad");
                    InputLockManager.RemoveControlLock("KCTEditNew");
                    InputLockManager.RemoveControlLock("KCTEditLaunch");
                    EditorLogic.fetch.Unlock("KCTEditorMouseLock");

                    ScrapYardWrapper.ProcessVessel(KCT_GameStates.editedVessel.ExtractedPartNodes);

                    KCT_GameStates.mergedVessels = new List<KCT_BuildListVessel>();

                    HighLogic.LoadScene(GameScenes.SPACECENTER);
                }
                GUILayout.EndHorizontal();
                if (KCT_GameStates.launchedVessel != null && !KCT_GameStates.launchedVessel.TanksFull())
                {
                    if (GUILayout.Button(LocalCache.btn_KCT_FillTanks)) // "Fill Tanks"
                    {
                        foreach (Part p in EditorLogic.fetch.ship.parts)
                        {
                            //fill as part prefab would be filled?
                            if (KCT_Utilities.PartIsProcedural(p))
                            {
                                foreach (PartResource rsc in p.Resources)
                                {
                                    if (KCT_GuiDataAndWhitelistItemsDatabase.validFuelRes.Contains(rsc.resourceName) && rsc.flowState)
                                    {
                                        rsc.amount = rsc.maxAmount;
                                    }
                                }
                            }
                            else
                            {
                                foreach (PartResource rsc in p.Resources)
                                {
                                    if (KCT_GuiDataAndWhitelistItemsDatabase.validFuelRes.Contains(rsc.resourceName) && rsc.flowState)
                                    {
                                        PartResource templateRsc = p.partInfo.partPrefab.Resources.FirstOrDefault(r => r.resourceName == rsc.resourceName);
                                        if (templateRsc != null)
                                            rsc.amount = templateRsc.amount;
                                    }
                                }
                            }
                        }
                    }
                }
                if (!showMergeSelectionList && KCT_GameStates.mergingAvailable)
                {
                    if (GUILayout.Button(LocalCache.btn_KCT_MergeBuilt)) // "Merge Built Vessel"
                    {
                        showMergeSelectionList = true;
                    }
                }
                if (showMergeSelectionList && KCT_GameStates.mergingAvailable)
                {
                    if (GUILayout.Button(LocalCache.btn_HideMergeSelection)) // "Hide Merge Selection"
                    {
                        showMergeSelectionList = false;
                    }

                    GUILayout.BeginVertical();
                    GUILayout.Label(LocalCache.str_KCT_ChooseVessel); // "Choose a vessel"

                    GUILayout.Label(LocalCache.str_locTxtVAB); // "VAB"
                    VABMergeScroll = GUILayout.BeginScrollView(VABMergeScroll, GUILayout.Height(KCT_UIScale.Px(5 * 26 + 5)), GUILayout.MaxHeight(1 * Screen.height / 4));

                    foreach (KCT_BuildListVessel vessel in KCT_GameStates.ActiveKSC.VABWarehouse)
                    {
                        if (vessel.id != ship.id && !KCT_GameStates.mergedVessels.Exists(x => x.id == vessel.id))
                        {
                            if (GUILayout.Button(vessel.shipName))
                            {
                                ShipConstruct mergedShip = new ShipConstruct();
                                mergedShip.LoadShip(vessel.shipNode);
                                EditorLogic.fetch.SpawnConstruct(mergedShip);

                                KCT_GameStates.mergedVessels.Add(vessel);
                            }
                        }
                    }
                    GUILayout.EndScrollView();

                    GUILayout.Label(LocalCache.str_locTxtSPH); // "SPH"
                    SPHMergeScroll = GUILayout.BeginScrollView(SPHMergeScroll, GUILayout.Height(KCT_UIScale.Px(5 * 26 + 5)), GUILayout.MaxHeight(1 * Screen.height / 4));

                    foreach (KCT_BuildListVessel vessel in KCT_GameStates.ActiveKSC.SPHWarehouse)
                    {
                        if (vessel.id != ship.id && !KCT_GameStates.mergedVessels.Exists(x => x.id == vessel.id))
                        {
                            if (GUILayout.Button(vessel.shipName))
                            {
                                ShipConstruct mergedShip = new ShipConstruct();
                                mergedShip.LoadShip(vessel.shipNode);
                                EditorLogic.fetch.SpawnConstruct(mergedShip);

                                KCT_GameStates.mergedVessels.Add(vessel);
                            }
                        }
                    }
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();
                }
            }

            GUILayout.EndVertical();
            if (!Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2))
                GUI.DragWindow();

            CheckEditorLock();
            ClampWindow(ref editorWindowPosition, strict: false);
        }

        public static void DrawSOIAlertWindow(int windowID)
        {
            GUILayout.BeginVertical();
            GUILayout.Label("   " + LocalCache.str_SOI_SoIStopWarp, GUILayout.ExpandHeight(true)); // Warp stopped due to SOI change.
            GUILayout.Label(LocalCache.str_SOI_VesselName + " " + KCT_GameStates.lastSOIVessel, GUILayout.ExpandHeight(true)); // Vessel name:
            if (GUILayout.Button(LocalCache.Btn_Close)) // "Close"
            {
                showSOIAlert = false;
            }
            GUILayout.EndVertical();
            if (!Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2))
                GUI.DragWindow();
        }

        public static void DrawLaunchAlert(int windowID)
        {
            GUILayout.BeginVertical();
            if (GUILayout.Button(LocalCache.btn_KCT_Build + (KCT_GameStates.settings.WindowMode != 1 ? " " + LocalCache.str_KCTVessel_string : "")))  // "Build"Vessel
            {
                KCT_Utilities.AddVesselToBuildList();
                //SwitchCurrentPartCategory();

                KCT_Utilities.RecalculateEditorBuildTime(EditorLogic.fetch.ship);
                showLaunchAlert = false;
                unlockEditor = true;
                KCT_GUI.centralWindowPosition.width = KCT_UIScale.Px(150);
            }
            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                showLaunchAlert = false;
                centralWindowPosition.height = 1;
                unlockEditor = true;
                KCT_GUI.centralWindowPosition.width = KCT_UIScale.Px(150);
            }
            GUILayout.EndVertical();
            if (KCT_GameStates.settings.WindowMode != 1)
                CenterWindow(ref centralWindowPosition);
        }

        public static void ResetBLWindow(bool deselectList = true)
        {
            buildListWindowPosition.height = 1;
            buildListWindowPosition.width = KCT_UIScale.Px(500);
            if (deselectList)
                SelectList("None");

            //  listWindow = -1;
        }

        private static void ScrapVessel()
        {
            InputLockManager.RemoveControlLock("KCTPopupLock");
            //List<KCT_BuildListVessel> buildList = b.
            KCT_BuildListVessel b = KCT_Utilities.FindBLVesselByID(IDSelected);// = listWindow == 0 ? KCT_GameStates.VABList[IndexSelected] : KCT_GameStates.SPHList[IndexSelected];
            if (b == null)
            {
                KCTDebug.Log("Tried to remove a vessel that doesn't exist!");
                return;
            }
            KCTDebug.Log("Scrapping " + b.shipName);
            if (!b.isFinished)
            {
                List<ConfigNode> parts = b.ExtractedPartNodes;
                //double costCompleted = 0;
                //foreach (ConfigNode p in parts)
                //{
                //    costCompleted += KCT_Utilities.GetPartCostFromNode(p);
                //}
                //costCompleted = (costCompleted * b.ProgressPercent() / 100);
                b.RemoveFromBuildList();

                //only add parts that were already a part of the inventory
                if (ScrapYardWrapper.Available)
                {
                    List<ConfigNode> partsToReturn = new List<ConfigNode>();
                    foreach (ConfigNode partNode in parts)
                    {
                        if (ScrapYardWrapper.PartIsFromInventory(partNode))
                        {
                            partsToReturn.Add(partNode);
                        }
                    }
                    if (partsToReturn.Any())
                    {
                        ScrapYardWrapper.AddPartsToInventory(partsToReturn, false);
                    }
                }
            }
            else
            {
                b.RemoveFromBuildList();
                //add parts to inventory
                ScrapYardWrapper.AddPartsToInventory(b.ExtractedPartNodes, false); //don't count as a recovery
            }
            ScrapYardWrapper.SetProcessedStatus(ScrapYardWrapper.GetPartID(b.ExtractedPartNodes[0]), false);
            KCT_Utilities.AddFunds(b.GetTotalCost(), TransactionReasons.VesselRollout);
        }

        public static void DummyVoid() { InputLockManager.RemoveControlLock("KCTPopupLock"); }

        private static bool IsCrewable(List<Part> ship)
        {
            foreach (Part p in ship)
                if (p.CrewCapacity > 0) return true;
            return false;
        }

        private static int FirstCrewable(List<Part> ship)
        {
            for (int i = 0; i < ship.Count; i++)
            {
                //Part p = ship[i];
                //Debug.Log(p.partInfo.name+":"+p.CrewCapacity);
                if (ship[i].CrewCapacity > 0) return i;
            }
            return -1;
        }

        public static void DrawClearLaunch(int windowID)
        {
            GUILayout.BeginVertical();
            if (GUILayout.Button(LocalCache.btn_SiteNotClear_RecoverProceed)) // "Recover Flight and Proceed"
            {
                showClearLaunch = false;

                List<ProtoVessel> list = ShipConstruction.FindVesselsLandedAt(HighLogic.CurrentGame.flightState, KCT_GameStates.launchedVessel.launchSite);
                foreach (ProtoVessel pv in list)
                    ShipConstruction.RecoverVesselFromFlight(pv, HighLogic.CurrentGame.flightState);

                if (showAirlaunch)
                {
                    // Will be shown automatically as soon as showClearLaunch is set to false
                }
                else
                {
                    if (!IsCrewable(KCT_GameStates.launchedVessel.ExtractedParts))
                    {
                        KCT_GameStates.launchedVessel.Launch();
                    }
                    else
                    {
                        AssignInitialCrew();
                        showShipRoster = true;
                    }
                }
                centralWindowPosition.height = 1;
            }

            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                showClearLaunch = false;
                showAirlaunch = false;
                centralWindowPosition.height = 1;
            }
            GUILayout.EndVertical();
            CenterWindow(ref centralWindowPosition);
        }

        /// <summary>
        /// Assigns the initial crew to the roster, based on desired roster in the editor 
        /// </summary>
        public static void AssignInitialCrew()
        {
            KCT_GameStates.launchedCrew.Clear();
            pseudoParts = KCT_GameStates.launchedVessel.GetPseudoParts();
            parts = KCT_GameStates.launchedVessel.ExtractedParts;
            KCT_GameStates.launchedCrew = new List<CrewedPart>();
            foreach (PseudoPart pp in pseudoParts)
                KCT_GameStates.launchedCrew.Add(new CrewedPart(pp.uid, new List<ProtoCrewMember>()));
            //try to assign kerbals from the desired manifest
            if (!UseAvailabilityChecker && KCT_GameStates.launchedVessel.DesiredManifest?.Count > 0 && KCT_GameStates.launchedVessel.DesiredManifest.Exists(c => c != null))
            {
                KCTDebug.Log("Assigning desired crew manifest.");
                List<ProtoCrewMember> available = GetAvailableCrew(string.Empty);
                Queue<ProtoCrewMember> finalCrew = new Queue<ProtoCrewMember>();
                //try to assign crew from the desired manifest
                foreach (string name in KCT_GameStates.launchedVessel.DesiredManifest)
                {
                    //assign the kerbal with that name to each seat, in order. Let's try that
                    ProtoCrewMember crew = null;
                    if (!string.IsNullOrEmpty(name))
                    {
                        crew = available.Find(c => c.name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
                        if (crew != null && crew.rosterStatus != ProtoCrewMember.RosterStatus.Available) //only take those that are available
                        {
                            crew = null;
                        }
                    }

                    finalCrew.Enqueue(crew);
                }

                //check if any of these crew are even available, if not then go back to CrewFirstAvailable
                if (finalCrew.FirstOrDefault(c => c != null) == null)
                {
                    KCTDebug.Log("Desired crew not available, falling back to default.");
                    CrewFirstAvailable();
                    return;
                }

                //Put the crew where they belong
                for (int i = 0; i < parts.Count; i++)
                {
                    Part part = parts[i];
                    for (int seat = 0; seat < part.CrewCapacity; seat++)
                    {
                        if (finalCrew.Count > 0)
                        {
                            ProtoCrewMember crewToInsert = finalCrew.Dequeue();
                            KCTDebug.Log("Assigning " + (crewToInsert?.name ?? "null"));
                            KCT_GameStates.launchedCrew[i].crewList.Add(crewToInsert); //even add the nulls, then they should match 1 to 1
                        }
                    }
                }
            }
            else
            {
                CrewFirstAvailable();
            }
        }

        private static int partIndexToCrew;
        private static int indexToCrew;
        //private static List<String> partNames;
        private static List<PseudoPart> pseudoParts;
        private static List<Part> parts;
        public static bool randomCrew, autoHire;
        public static List<ProtoCrewMember> AvailableCrew;
        public static List<ProtoCrewMember> PossibleCrewForPart = new List<ProtoCrewMember>();
        public static void DrawShipRoster(int windowID)
        {
            System.Random rand = new System.Random();
            GUILayout.BeginVertical(GUILayout.ExpandHeight(true), GUILayout.MaxHeight(Screen.height / 2));
            GUILayout.BeginHorizontal();
            randomCrew = GUILayout.Toggle(randomCrew, " " + LocalCache.btn_SelectCrew_RandomizeFilling); // Randomize Filling
            if (!UseAvailabilityChecker)
            {
                // Don't allow auto-hiring because the Availability Checker wouldn't allow assigining the new crewmember anyway
                autoHire = GUILayout.Toggle(autoHire, " " + LocalCache.btn_SelectCrew_AutoHireFilling); // Auto-Hire Applicants
            }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (AvailableCrew == null)
            {
                AvailableCrew = GetAvailableCrew(string.Empty);
            }


            if (GUILayout.Button(LocalCache.btn_SelectCrew_FillAll)) // "Fill All"
            {
                //foreach (AvailablePart p in KCT_GameStates.launchedVessel.GetPartNames())
                for (int j = 0; j < parts.Count; j++)
                {
                    Part p = parts[j];//KCT_Utilities.GetAvailablePartByName(KCT_GameStates.launchedVessel.GetPartNames()[j]).partPrefab;
                    if (p.CrewCapacity > 0)
                    {
                        if (UseAvailabilityChecker)
                        {
                            PossibleCrewForPart.Clear();
                            foreach (ProtoCrewMember pcm in AvailableCrew)
                                if (AvailabilityChecker(pcm, p.partInfo.name))
                                    PossibleCrewForPart.Add(pcm);
                        }
                        else
                            PossibleCrewForPart = AvailableCrew;

                        //if (!KCT_GameStates.launchedCrew.Keys.Contains(p.uid))
                        //KCT_GameStates.launchedCrew.Add(new List<ProtoCrewMember>());
                        for (int i = 0; i < p.CrewCapacity; i++)
                        {
                            if (KCT_GameStates.launchedCrew[j].crewList.Count <= i)
                            {
                                if (PossibleCrewForPart.Count > 0)
                                {
                                    int index = randomCrew ? new System.Random().Next(PossibleCrewForPart.Count) : 0;
                                    ProtoCrewMember crewMember = PossibleCrewForPart[index];
                                    if (crewMember != null)
                                    {
                                        KCT_GameStates.launchedCrew[j].crewList.Add(crewMember);
                                        PossibleCrewForPart.RemoveAt(index);
                                        if (PossibleCrewForPart != AvailableCrew)
                                            AvailableCrew.Remove(crewMember);
                                    }
                                }
                                else if (autoHire)
                                {
                                    if (HighLogic.CurrentGame.CrewRoster.Applicants.Count() == 0)
                                        HighLogic.CurrentGame.CrewRoster.GetNextApplicant();
                                    int index = randomCrew ? rand.Next(HighLogic.CurrentGame.CrewRoster.Applicants.Count() - 1) : 0;
                                    ProtoCrewMember hired = HighLogic.CurrentGame.CrewRoster.Applicants.ElementAt(index);
                                    HighLogic.CurrentGame.CrewRoster.HireApplicant(hired);
                                    List<ProtoCrewMember> activeCrew;
                                    activeCrew = KCT_GameStates.launchedCrew[j].crewList;
                                    if (activeCrew.Count > i)
                                    {
                                        activeCrew.Insert(i, hired);
                                        if (activeCrew[i + 1] == null)
                                            activeCrew.RemoveAt(i + 1);
                                    }
                                    else
                                    {
                                        for (int k = activeCrew.Count; k < i; k++)
                                        {
                                            activeCrew.Insert(k, null);
                                        }
                                        activeCrew.Insert(i, hired);
                                    }
                                    KCT_GameStates.launchedCrew[j].crewList = activeCrew;
                                }
                            }
                            else if (KCT_GameStates.launchedCrew[j].crewList[i] == null)
                            {
                                if (PossibleCrewForPart.Count > 0)
                                {
                                    int index = randomCrew ? new System.Random().Next(PossibleCrewForPart.Count) : 0;
                                    ProtoCrewMember crewMember = PossibleCrewForPart[index];
                                    if (crewMember != null)
                                    {
                                        KCT_GameStates.launchedCrew[j].crewList[i] = crewMember;
                                        PossibleCrewForPart.RemoveAt(index);
                                        if (PossibleCrewForPart != AvailableCrew)
                                            AvailableCrew.Remove(crewMember);
                                    }
                                }
                                else if (autoHire)
                                {
                                    if (HighLogic.CurrentGame.CrewRoster.Applicants.Count() == 0)
                                        HighLogic.CurrentGame.CrewRoster.GetNextApplicant();
                                    int index = randomCrew ? rand.Next(HighLogic.CurrentGame.CrewRoster.Applicants.Count() - 1) : 0;
                                    ProtoCrewMember hired = HighLogic.CurrentGame.CrewRoster.Applicants.ElementAt(index);
                                    HighLogic.CurrentGame.CrewRoster.HireApplicant(hired);
                                    List<ProtoCrewMember> activeCrew;
                                    activeCrew = KCT_GameStates.launchedCrew[j].crewList;
                                    if (activeCrew.Count > i)
                                    {
                                        activeCrew.Insert(i, hired);
                                        if (activeCrew[i + 1] == null)
                                            activeCrew.RemoveAt(i + 1);
                                    }
                                    else
                                    {
                                        for (int k = activeCrew.Count; k < i; k++)
                                        {
                                            activeCrew.Insert(k, null);
                                        }
                                        activeCrew.Insert(i, hired);
                                    }
                                    KCT_GameStates.launchedCrew[j].crewList = activeCrew;
                                }
                            }
                        }
                    }
                }
            }

            if (GUILayout.Button(LocalCache.btn_SelectCrew_ClearAll)) // "Clear All"
            {
                foreach (CrewedPart cP in KCT_GameStates.launchedCrew)
                {
                    cP.crewList.Clear();
                }
                PossibleCrewForPart.Clear();
                AvailableCrew = GetAvailableCrew(string.Empty);
            }
            GUILayout.EndHorizontal();
            int numberItems = 0;
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                Part p = parts[i];

                //foreach (Part p in parts)
                //{
                //Part p = KCT_Utilities.GetAvailablePartByName(s).partPrefab;
                if (p.CrewCapacity > 0)
                {
                    numberItems += 1 + p.CrewCapacity;
                }
            }

            bool foundAssignableCrew = false;
            scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(KCT_UIScale.Px(numberItems * 25 + 10)), GUILayout.MaxHeight(Screen.height / 2));
            for (int j = 0; j < parts.Count; j++)
            {
                //Part p = KCT_Utilities.GetAvailablePartByName(KCT_GameStates.launchedVessel.GetPartNames()[j]).partPrefab;
                Part p = parts[j];
                if (p.CrewCapacity > 0)
                {
                    if (UseAvailabilityChecker)
                    {
                        PossibleCrewForPart.Clear();
                        foreach (ProtoCrewMember pcm in AvailableCrew)
                            if (AvailabilityChecker(pcm, p.partInfo.name))
                                PossibleCrewForPart.Add(pcm);
                    }
                    else
                        PossibleCrewForPart = AvailableCrew;

                    foundAssignableCrew |= PossibleCrewForPart.Count > 0;

                    GUILayout.BeginHorizontal();
                    GUILayout.Label(p.partInfo.title.Length <= 25 ? p.partInfo.title : p.partInfo.title.Substring(0, 25));
                    if (GUILayout.Button(LocalCache.btn_SelectCrew_Fill, GUILayout.Width(KCT_UIScale.Px(75)))) // "Fill"
                    {
                        if (KCT_GameStates.launchedCrew.Find(part => part.partID == p.craftID) == null)
                            KCT_GameStates.launchedCrew.Add(new CrewedPart(p.craftID, new List<ProtoCrewMember>()));
                        for (int i = 0; i < p.CrewCapacity; i++)
                        {
                            if (KCT_GameStates.launchedCrew[j].crewList.Count <= i)
                            {
                                if (PossibleCrewForPart.Count > 0)
                                {
                                    int index = randomCrew ? new System.Random().Next(PossibleCrewForPart.Count) : 0;
                                    ProtoCrewMember crewMember = PossibleCrewForPart[index];
                                    if (crewMember != null)
                                    {
                                        KCT_GameStates.launchedCrew[j].crewList.Add(crewMember);
                                        PossibleCrewForPart.RemoveAt(index);
                                        if (PossibleCrewForPart != AvailableCrew)
                                            AvailableCrew.Remove(crewMember);
                                    }
                                }
                                else if (autoHire)
                                {
                                    if (HighLogic.CurrentGame.CrewRoster.Applicants.Count() == 0)
                                        HighLogic.CurrentGame.CrewRoster.GetNextApplicant();
                                    int index = randomCrew ? rand.Next(HighLogic.CurrentGame.CrewRoster.Applicants.Count() - 1) : 0;
                                    ProtoCrewMember hired = HighLogic.CurrentGame.CrewRoster.Applicants.ElementAt(index);
                                    HighLogic.CurrentGame.CrewRoster.HireApplicant(hired);
                                    List<ProtoCrewMember> activeCrew;
                                    activeCrew = KCT_GameStates.launchedCrew[j].crewList;
                                    if (activeCrew.Count > i)
                                    {
                                        activeCrew.Insert(i, hired);
                                        if (activeCrew[i + 1] == null)
                                            activeCrew.RemoveAt(i + 1);
                                    }
                                    else
                                    {
                                        for (int k = activeCrew.Count; k < i; k++)
                                        {
                                            activeCrew.Insert(k, null);
                                        }
                                        activeCrew.Insert(i, hired);
                                    }
                                    KCT_GameStates.launchedCrew[j].crewList = activeCrew;
                                }
                            }
                            else if (KCT_GameStates.launchedCrew[j].crewList[i] == null)
                            {
                                if (PossibleCrewForPart.Count > 0)
                                {
                                    int index = randomCrew ? new System.Random().Next(PossibleCrewForPart.Count) : 0;
                                    KCT_GameStates.launchedCrew[j].crewList[i] = PossibleCrewForPart[index];
                                    if (PossibleCrewForPart != AvailableCrew)
                                        AvailableCrew.Remove(PossibleCrewForPart[index]);
                                    PossibleCrewForPart.RemoveAt(index);
                                }
                                else if (autoHire)
                                {
                                    if (HighLogic.CurrentGame.CrewRoster.Applicants.Count() == 0)
                                        HighLogic.CurrentGame.CrewRoster.GetNextApplicant();
                                    int index = randomCrew ? rand.Next(HighLogic.CurrentGame.CrewRoster.Applicants.Count() - 1) : 0;
                                    ProtoCrewMember hired = HighLogic.CurrentGame.CrewRoster.Applicants.ElementAt(index);
                                    HighLogic.CurrentGame.CrewRoster.HireApplicant(hired);
                                    List<ProtoCrewMember> activeCrew;
                                    activeCrew = KCT_GameStates.launchedCrew[j].crewList;
                                    if (activeCrew.Count > i)
                                    {
                                        activeCrew.Insert(i, hired);
                                        if (activeCrew[i + 1] == null)
                                            activeCrew.RemoveAt(i + 1);
                                    }
                                    else
                                    {
                                        for (int k = activeCrew.Count; k < i; k++)
                                        {
                                            activeCrew.Insert(k, null);
                                        }
                                        activeCrew.Insert(i, hired);
                                    }
                                    KCT_GameStates.launchedCrew[j].crewList = activeCrew;
                                }
                            }
                        }
                    }

                    if (GUILayout.Button(LocalCache.btn_SelectCrew_Clear, GUILayout.Width(KCT_UIScale.Px(75)))) // "Clear"
                    {
                        KCT_GameStates.launchedCrew[j].crewList.Clear();
                        PossibleCrewForPart.Clear();
                        AvailableCrew = GetAvailableCrew(string.Empty);
                    }
                    GUILayout.EndHorizontal();

                    for (int i = 0; i < p.CrewCapacity; i++)
                    {
                        GUILayout.BeginHorizontal();
                        if (i < KCT_GameStates.launchedCrew[j].crewList.Count && KCT_GameStates.launchedCrew[j].crewList[i] != null)
                        {
                            foundAssignableCrew = true;
                            ProtoCrewMember kerbal = KCT_GameStates.launchedCrew[j].crewList[i];
                            GUILayout.Label(kerbal.name + ", " + kerbal.experienceTrait.Title + " " + kerbal.experienceLevel); //Display the kerbal currently in the seat, followed by occupation and level
                            if (GUILayout.Button(LocalCache.btn_SelectCrew_Remove, GUILayout.Width(KCT_UIScale.Px(120)))) // "Remove"
                            {
                                KCT_GameStates.launchedCrew[j].crewList[i].rosterStatus = ProtoCrewMember.RosterStatus.Available;
                                //KCT_GameStates.launchedCrew[j].RemoveAt(i);
                                KCT_GameStates.launchedCrew[j].crewList[i] = null;
                                AvailableCrew = GetAvailableCrew(string.Empty);
                            }
                        }
                        else
                        {
                            GUILayout.BeginHorizontal();
                            GUILayout.Label(LocalCache.str_SelectCrew_Empty); // "Empty"
                            if (PossibleCrewForPart.Count > 0 && GUILayout.Button(LocalCache.btn_SelectCrew_Add, GUILayout.Width(KCT_UIScale.Px(120)))) // "Add"
                            {
                                showShipRoster = false;
                                showCrewSelect = true;
                                partIndexToCrew = j;
                                indexToCrew = i;
                                crewListWindowPosition.height = 1;
                            }
                            if (!UseAvailabilityChecker && AvailableCrew.Count == 0 && GUILayout.Button(LocalCache.btn_SelectCrew_HireNew, GUILayout.Width(KCT_UIScale.Px(120)))) // "Hire New"
                            {
                                int index = randomCrew ? rand.Next(HighLogic.CurrentGame.CrewRoster.Applicants.Count() - 1) : 0;
                                ProtoCrewMember hired = HighLogic.CurrentGame.CrewRoster.Applicants.ElementAt(index);
                                //hired.rosterStatus = ProtoCrewMember.RosterStatus.AVAILABLE;
                                //HighLogic.CurrentGame.CrewRoster.AddCrewMember(hired);
                                HighLogic.CurrentGame.CrewRoster.HireApplicant(hired);
                                List<ProtoCrewMember> activeCrew;
                                activeCrew = KCT_GameStates.launchedCrew[j].crewList;
                                if (activeCrew.Count > i)
                                {
                                    activeCrew.Insert(i, hired);
                                    if (activeCrew[i + 1] == null)
                                        activeCrew.RemoveAt(i + 1);
                                }
                                else
                                {
                                    for (int k = activeCrew.Count; k < i; k++)
                                    {
                                        activeCrew.Insert(k, null);
                                    }
                                    activeCrew.Insert(i, hired);
                                }
                                //availableCrew.Remove(crew);
                                KCT_GameStates.launchedCrew[j].crewList = activeCrew;
                            }
                            GUILayout.EndHorizontal();
                        }
                        GUILayout.EndHorizontal();
                    }
                }
            }
            GUILayout.EndScrollView();

            if (UseAvailabilityChecker && !foundAssignableCrew)
            {
                if (orangeText == null)
                {
                    orangeText = new GUIStyle(GUI.skin.label);
                    orangeText.normal.textColor = XKCDColors.Orange;
                }
                GUILayout.Label(LocalCache.str_SelectCrew_NoCrew, orangeText); // "No trained crew found for this cockpit or capsule. Check proficiency and mission training status of your astronauts."
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalCache.btn_Launch)) // "Launch"
            {
                CheckTanksAndLaunch(false);
            }
            if (KCT_GameStates.launchedVessel != null && !KCT_GameStates.launchedVessel.TanksFull())
            {
                if (GUILayout.Button(LocalCache.btn_SelectCrew_FillTanksLaunch)) // "Fill Tanks & Launch"
                {
                    CheckTanksAndLaunch(true);
                }
            }

            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                showShipRoster = false;
                KCT_GameStates.launchedCrew.Clear();
                crewListWindowPosition.height = 1;

                KCT_GameStates.settings.RandomizeCrew = randomCrew;
                KCT_GameStates.settings.AutoHireCrew = autoHire;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            CenterWindow(ref crewListWindowPosition);
        }

        static void CheckTanksAndLaunch(bool fillTanks)
        {
            KCT_GameStates.settings.RandomizeCrew = randomCrew;
            KCT_GameStates.settings.AutoHireCrew = autoHire;
            
            KCT_GameStates.launchedVessel.Launch(fillTanks);

            showShipRoster = false;
            crewListWindowPosition.height = 1;
        }
        public static void CrewFirstAvailable()
        {
            int partIndex = FirstCrewable(parts);
            if (partIndex > -1)
            {
                Part p = parts[partIndex];
                if (KCT_GameStates.launchedCrew.Find(part => part.partID == p.craftID) == null)
                    KCT_GameStates.launchedCrew.Add(new CrewedPart(p.craftID, new List<ProtoCrewMember>()));
                AvailableCrew = GetAvailableCrew(p.partInfo.name);
                for (int i = 0; i < p.CrewCapacity; i++)
                {
                    if (KCT_GameStates.launchedCrew[partIndex].crewList.Count <= i)
                    {
                        if (AvailableCrew.Count > 0)
                        {
                            int index = randomCrew ? new System.Random().Next(AvailableCrew.Count) : 0;
                            ProtoCrewMember crewMember = AvailableCrew[index];
                            if (crewMember != null)
                            {
                                KCT_GameStates.launchedCrew[partIndex].crewList.Add(crewMember);
                                AvailableCrew.RemoveAt(index);
                            }
                        }
                    }
                    else if (KCT_GameStates.launchedCrew[partIndex].crewList[i] == null)
                    {
                        if (AvailableCrew.Count > 0)
                        {
                            int index = randomCrew ? new System.Random().Next(AvailableCrew.Count) : 0;
                            KCT_GameStates.launchedCrew[partIndex].crewList[i] = AvailableCrew[index];
                            AvailableCrew.RemoveAt(index);
                        }
                    }
                }
            }
        }

        private static List<ProtoCrewMember> GetAvailableCrew(string partName)
        {
            List<ProtoCrewMember> availableCrew = new List<ProtoCrewMember>();
            List<ProtoCrewMember> roster;
            if (CrewRandR.API.Available)
                roster = CrewRandR.API.AvailableCrew.ToList();
            else
                roster = HighLogic.CurrentGame.CrewRoster.Crew.ToList();

            foreach (ProtoCrewMember crewMember in roster) //Initialize available crew list
            {
                bool available = true;
                if ((!UseAvailabilityChecker || string.IsNullOrEmpty(partName)) || AvailabilityChecker(crewMember, partName))
                {
                    if (crewMember.rosterStatus == ProtoCrewMember.RosterStatus.Available && !crewMember.inactive)
                    {
                        foreach (CrewedPart cP in KCT_GameStates.launchedCrew)
                        {
                            if (cP.crewList.Contains(crewMember))
                            {
                                available = false;
                                break;
                            }
                        }
                    }
                    else
                        available = false;
                    if (available)
                        availableCrew.Add(crewMember);
                }
            }


            foreach (ProtoCrewMember crewMember in HighLogic.CurrentGame.CrewRoster.Tourist) //Get tourists
            {
                bool available = true;
                if (crewMember.rosterStatus == ProtoCrewMember.RosterStatus.Available && !crewMember.inactive)
                {
                    foreach (CrewedPart cP in KCT_GameStates.launchedCrew)
                    {
                        if (cP.crewList.Contains(crewMember))
                        {
                            available = false;
                            break;
                        }
                    }
                }
                else
                    available = false;
                if (available)
                    availableCrew.Add(crewMember);
            }


            return availableCrew;
        }
        enum SortBy { name, type, level };
        static string[] sortNames = { LocalCache.KCT_SortBys_Name, LocalCache.KCT_SortBys_Type, LocalCache.KCT_SortBys_Level }; // "Name""Type""Level"
        static SortBy first = SortBy.name;
        static SortBy second = SortBy.level;
        static SortBy third;

        // Find out if the Community Trait Icons are installed
        internal static bool useCTI = CTIWrapper.initCTIWrapper() && CTIWrapper.CTI.Loaded;

        static void SortPossibleCrew()
        {
            //var newList = PossibleCrewForPart.OrderBy(o => o.name).ToList();
            PossibleCrewForPart.Sort(
                delegate (ProtoCrewMember p1, ProtoCrewMember p2)
                {
                    int c1 = 0;
                    switch (first)
                    {
                        case SortBy.name:
                            c1 = p1.name.CompareTo(p2.name);
                            break;
                        case SortBy.level:
                            c1 = p1.experienceLevel.CompareTo(p2.experienceLevel);
                            break;
                        case SortBy.type:
                            c1 = p1.experienceTrait﻿.Config.Name﻿.CompareTo(p2.experienceTrait﻿.Config.Name﻿);
                            break;
                    }
                    if (c1 == 0)
                    {
                        switch (second)
                        {
                            case SortBy.name:
                                c1 = p1.name.CompareTo(p2.name);
                                break;
                            case SortBy.level:
                                c1 = p1.experienceLevel.CompareTo(p2.experienceLevel);
                                break;
                            case SortBy.type:
                                c1 = p1.experienceTrait﻿.Config.Name﻿.CompareTo(p2.experienceTrait﻿.Config.Name﻿);
                                break;
                        }
                    }
                    return c1;
                }
            );
        }

        static float GetStringSize(string s)
        {
            GUIContent content = new GUIContent(s);

            GUIStyle style = GUI.skin.box;
            style.alignment = TextAnchor.MiddleLeft;

            // Compute how large the button needs to be.
            Vector2 size = style.CalcSize(content);

            return size.x;
        }

        public static Texture2D GetKerbalIcon(ProtoCrewMember pcm)
        {
            String type = "suit";
            switch (pcm.type)
            {
                case (ProtoCrewMember.KerbalType.Applicant):
                    type = "recruit";
                    break;
                case (ProtoCrewMember.KerbalType.Tourist):
                    type = "tourist";
                    break;
                default:
                    if (pcm.rosterStatus == ProtoCrewMember.RosterStatus.Assigned && pcm.KerbalRef.InVessel.vesselType == VesselType.EVA)
                        type = "eva";
                    else if (pcm.veteran)
                        type += "_orange";
                    break;
            }
            String textureName = "kerbalicon_" + type + (pcm.gender == ProtoCrewMember.Gender.Female ? "_female" : String.Empty);

            String suffix = pcm.GetKerbalIconSuitSuffix();
            if (String.IsNullOrEmpty(suffix))
                return AssetBase.GetTexture(textureName);
            else
                return Expansions.Missions.MissionsUtils.METexture("Kerbals/Textures/kerbalIcons/" + textureName + suffix + ".tif");
        }

        public static void DrawCrewSelect(int windowID)
        {
            //List<ProtoCrewMember> availableCrew = CrewAvailable();
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true), GUILayout.MaxHeight(Screen.height / 2));
            GUILayout.BeginHorizontal(GUILayout.ExpandWidth(true));

            GUILayout.Label(LocalCache.str_SelectCrewLaunch_Sort); // "Sort:"

            if (GUILayout.Button("▲", GUILayout.Width(KCT_UIScale.Px(20))))
            {
                third = first;
                first--;
                if (first < 0)
                    first = SortBy.level;
                if (first == second)
                    second = third;
                SortPossibleCrew();
            }
            GUILayout.Label(sortNames[(int)first]);
            if (GUILayout.Button("▼", GUILayout.Width(KCT_UIScale.Px(20))))
            {
                third = first;
                first++;
                if (first > SortBy.level)
                    first = SortBy.name;
                if (first == second)
                    second = third;
                SortPossibleCrew();
            }
            GUILayout.Space(KCT_UIScale.Px(10));
            if (GUILayout.Button("▲", GUILayout.Width(KCT_UIScale.Px(20))))
            {
                second--;
                if (second < 0)
                    second = SortBy.level;
                if (second == first)
                {
                    second--;
                    if (second < 0)
                        second = SortBy.level;
                }
                SortPossibleCrew();
            }
            GUILayout.Label(sortNames[(int)second]);
            if (GUILayout.Button("▼", GUILayout.Width(KCT_UIScale.Px(20))))
            {
                second++;
                if (second > SortBy.level)
                    second = SortBy.name;
                if (second == first)
                {
                    second++;
                    if (second > SortBy.level)
                        second = SortBy.name;
                }
                SortPossibleCrew();
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(KCT_UIScale.Px(PossibleCrewForPart.Count * 28 * 2 + 35)), GUILayout.MaxHeight(Screen.height / 2));

            float cWidth = KCT_UIScale.Px(80f);

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_SelectCrewLaunch_CrewName); // "Name:"
            GUILayout.Label(LocalCache.str_SelectCrewLaunch_Courage, GUILayout.Width(cWidth)); // "Courage:"
            GUILayout.Label(LocalCache.str_SelectCrewLaunch_Stupidity, GUILayout.Width(cWidth)); // "Stupidity:"
            //GUILayout.Space(cWidth/2);
            GUILayout.EndHorizontal();


            var oldBtnAlignment = GUI.skin.button.alignment;
            foreach (ProtoCrewMember crew in PossibleCrewForPart)
            {
                GUILayout.BeginHorizontal();
                //GUILayout.Label(crew.name);

                // Use Community Trait Icons if available
                string traitInfo = crew.experienceTrait.Title + " (" + crew.experienceLevel + ") " + new String('★', crew.experienceLevel);
                string name = crew.name;

                float traitWidth = GetStringSize(traitInfo);
                while (GetStringSize(name) < traitWidth)
                    name += " ";

                string btnTxt = name + "\n" + traitInfo;


                bool b;
                GUIContent gc;
                if (useCTI)
                {
                    var t = CTIWrapper.CTI.getTrait(crew.experienceTrait﻿.Config.Name﻿);
                    if (t != null)
                        gc = new GUIContent(btnTxt, t.Icon);
                    else
                        gc = new GUIContent(btnTxt);

                    GUI.skin.button.alignment = TextAnchor.MiddleLeft;
                    b = GUILayout.Button(gc, GUILayout.Height(KCT_UIScale.Px(56)));
                    GUI.skin.button.alignment = oldBtnAlignment;
                }
                else
                {
                    gc = new GUIContent(btnTxt);
                    b = GUILayout.Button(gc, GUILayout.Height(KCT_UIScale.Px(56)));
                }


                if (b)
                //if (GUILayout.Button( crew.name+"\n"+crew.experienceTrait.Title+" ("+crew.experienceLevel + ") " + stars, bStyle))
                {
                    List<ProtoCrewMember> activeCrew;
                    activeCrew = KCT_GameStates.launchedCrew[partIndexToCrew].crewList;
                    if (activeCrew.Count > indexToCrew)
                    {
                        activeCrew.Insert(indexToCrew, crew);
                        if (activeCrew[indexToCrew + 1] == null)
                            activeCrew.RemoveAt(indexToCrew + 1);
                    }
                    else
                    {
                        for (int i = activeCrew.Count; i < indexToCrew; i++)
                        {
                            activeCrew.Insert(i, null);
                        }
                        activeCrew.Insert(indexToCrew, crew);
                    }
                    PossibleCrewForPart.Remove(crew);
                    KCT_GameStates.launchedCrew[partIndexToCrew].crewList = activeCrew;
                    showCrewSelect = false;
                    showShipRoster = true;
                    crewListWindowPosition.height = 1;
                    break;
                }
                GUILayout.HorizontalSlider(crew.courage, 0, 1, KCT_UIScale.HighLogicSkin.horizontalSlider, KCT_UIScale.HighLogicSkin.horizontalSliderThumb, GUILayout.Width(cWidth));
                GUILayout.HorizontalSlider(crew.stupidity, 0, 1, KCT_UIScale.HighLogicSkin.horizontalSlider, KCT_UIScale.HighLogicSkin.horizontalSliderThumb, GUILayout.Width(cWidth));

                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();

            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                showCrewSelect = false;
                showShipRoster = true;
                crewListWindowPosition.height = 1;
            }
            GUILayout.EndVertical();
            CenterWindow(ref crewListWindowPosition);
        }

        public static bool forceStopWarp, disableAllMsgs, debug, overrideLaunchBtn, autoAlarms, autoStockAlarms;
        public static bool debugUpdateChecking;
        public static int newTimewarp;

        public static double reconSplit;
        public static string newRecoveryModDefault;
        public static bool disableBuildTimesDefault, instantTechUnlockDefault, enableAllBodiesDefault, reconDefault, instantKSCUpgradeDefault;

        private static void ShowSettings()
        {
            newTimewarp = KCT_GameStates.settings.MaxTimeWarp;
            forceStopWarp = KCT_GameStates.settings.ForceStopWarp;
            disableAllMsgs = KCT_GameStates.settings.DisableAllMessages;
            debug = KCT_GameStates.settings.Debug;
            overrideLaunchBtn = KCT_GameStates.settings.OverrideLaunchButton;
            autoAlarms = KCT_GameStates.settings.AutoKACAlarms;
            autoStockAlarms = KCT_GameStates.settings.AutoStockAlarms;
            debugUpdateChecking = KCT_GameStates.settings.CheckForDebugUpdates;

            showSettings = !showSettings;
        }

#if false
        public static void CheckToolbar()
        {
           // bool vis;
        }
#endif
        private static int upgradeWindowHolder = 0;
        public static double sciCost = -13, fundsCost = -13;
        public static double nodeRate = -13, upNodeRate = -13;
        public static double researchRate = -13, upResearchRate = -13;
        private static int availablePoints;
        private static int buyModifier = 1;
        private static int sciDelta = 1, fundsDelta = 1;
        private static int researchDelta = 1, nodeDelta = 1;
        private static GUIStyle cannotAffordStyle;

        private static GUIStyle GetCannotAffordStyle()
        {
            if (cannotAffordStyle == null)
            {
                cannotAffordStyle = new GUIStyle(GUI.skin.button);
                cannotAffordStyle.normal.textColor = Color.red;
                cannotAffordStyle.active.textColor = cannotAffordStyle.normal.textColor;
                cannotAffordStyle.hover.textColor = cannotAffordStyle.normal.textColor;
            }
            return cannotAffordStyle;
        }
        
        private static double CalcPointCost(ref int pointDelta, double maxCost, string formulaName, int gameStateIndex)
        {
            int purchasedUpgrades = KCT_GameStates.PurchasedUpgrades[gameStateIndex];
            var variables = new Dictionary<string, string>();
            variables.Add("N", purchasedUpgrades.ToString());
            double cumulativeCost = 0;
            double nextCost = KCT_MathParsing.GetStandardFormulaValue(formulaName, variables);

            if (nextCost < 0)
            {
                return -1;
            }

            if (pointDelta < 0)
            {
                pointDelta = 0;
                do
                {
                    pointDelta++;
                    cumulativeCost += nextCost;
                    variables["N"] = (purchasedUpgrades + pointDelta).ToString();
                    nextCost = KCT_MathParsing.GetStandardFormulaValue(formulaName, variables);
                }
                while (cumulativeCost + nextCost <= maxCost);
            }
            else
            {
                for (int i = 0; i < pointDelta; i++)
                {
                    variables["N"] = (purchasedUpgrades + i).ToString();
                    cumulativeCost += KCT_MathParsing.GetStandardFormulaValue(formulaName, variables);
                }
            }
            return cumulativeCost;
        }

        private static void DrawRateSection(KCT_BuildListVessel.ListType type, KCT_KSC KSC, List<int> upgrades, List<double> rates)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(type.ToString() + " " + LocalCache.str_Upgrades_Upgrades); // " Upgrades"
            GUILayout.Label(buyModifier < 0 ? Localizer.Format("#KCT_Upgrades_VABSPHUpgradesAddPointsMAX", buyModifier) : Localizer.Format("#KCT_Upgrades_RDUpgradesAddPoints", buyModifier), GUILayout.ExpandWidth(false)); // "+" + ((buyModifier < 0) ? "MAX" : buyModifier.ToString()) + " Point" + (buyModifier == 1 ? "" : "s")
            GUILayout.EndHorizontal();
            scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(KCT_UIScale.Px((upgrades.Count + 1) * 26 + 5)), GUILayout.MaxHeight(1 * Screen.height / 4));
            GUILayout.BeginVertical();
            for (int i = 0; i < rates.Count; i++)
            {
                int pointsDelta = buyModifier;
                if (pointsDelta < 0)
                {
                    if (i == 0) pointsDelta = availablePoints;
                    else if (i > rates.Count) pointsDelta = 0;
                    else
                    {
                        pointsDelta = 1;
                        while (pointsDelta < availablePoints && KCT_Utilities.GetBuildRate(i, type, KSC, pointsDelta + 1) <= rates[i - 1])
                        {
                            pointsDelta++;
                        }
                    }
                }
                double rate = KCT_Utilities.GetBuildRate(i, type, KSC);
                double upgraded = KCT_Utilities.GetBuildRate(i, type, KSC, true);
                double deltaUpgraded = KCT_Utilities.GetBuildRate(i, type, KSC, pointsDelta);
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_Rate + " " + (i + 1)); // Rate
                GUILayout.Label(rate + " " + LocalCache.str_BuildPointPS); // BP/s
                if (availablePoints > 0 && (i == 0 || upgraded <= KCT_Utilities.GetBuildRate(i - 1, type, KSC)) && upgraded - rate > 0)
                {
                    bool canAfford = (availablePoints >= pointsDelta) && (i == 0 || deltaUpgraded <= KCT_Utilities.GetBuildRate(i - 1, type, KSC));
                    var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                    if (GUILayout.Button("+" + Math.Round(deltaUpgraded - rate, 3), style, GUILayout.Width(KCT_UIScale.Px(55))) && canAfford)
                    {
                        if (i >= upgrades.Count)
                            upgrades.Add(pointsDelta);
                        else
                            upgrades[i] += pointsDelta;

                        KSC.RecalculateBuildRates();
                        KSC.RecalculateUpgradedBuildRates();
                    }
                }
                GUILayout.EndHorizontal();
            }

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
        }

        private static void DrawUpgradeWindow(int windowID)
        {
            int spentPoints = KCT_Utilities.TotalSpentUpgrades();
            int upgrades = KCT_Utilities.TotalUpgradePoints();

            bool cacheInvalid = false;
            
            if(availablePoints != upgrades - spentPoints)
            {
                cacheInvalid = true;
                availablePoints = upgrades - spentPoints;
            }

            int oldByModifier = buyModifier;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                buyModifier = 5;
            }
            else if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
            {
                buyModifier = 100;
            }
            else if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
            {
                buyModifier = -1;
            }
            else
            {
                buyModifier = 1;
            }
            cacheInvalid |= buyModifier != oldByModifier;

            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Upgrades_TotalPoints, GUILayout.Width(KCT_UIScale.Px(90))); // "Total Points:"
            GUILayout.Label(upgrades.ToString());
            GUILayout.Label(Localizer.Format("#KCT_Upgrades_Available", availablePoints)); // "Available: " + availablePoints
            //  if (KCT_Utilities.RSSActive)
            //     GUILayout.Label("Minimum Available: ");
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Upgrades_PointsinVAB, GUILayout.Width(KCT_UIScale.Px(90))); // "Points in VAB:"
            GUILayout.Label(KCT_Utilities.SpentUpgradesFor(SpaceCenterFacility.VehicleAssemblyBuilding).ToString());
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Upgrades_PointsinSPH, GUILayout.Width(KCT_UIScale.Px(90))); // "Points in SPH:"
            GUILayout.Label(KCT_Utilities.SpentUpgradesFor(SpaceCenterFacility.SpaceplaneHangar).ToString());
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Upgrades_PointsinRD, GUILayout.Width(KCT_UIScale.Px(90))); // "Points in R&D:"
            GUILayout.Label(KCT_Utilities.SpentUpgradesFor(SpaceCenterFacility.ResearchAndDevelopment).ToString());
            GUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(KCT_PresetManager.Instance.ActivePreset.formulaSettings.UpgradesForScience) &&
                KCT_GameStates.SciPointsTotal >= 0)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_Upgrades_TotalScience, GUILayout.Width(KCT_UIScale.Px(90))); // "Total science:"
                GUILayout.Label(((int)KCT_GameStates.SciPointsTotal).ToString());
                GUILayout.EndHorizontal();
            }

            if (KCT_Utilities.CurrentGameHasScience())
            {
                if (sciCost == -13 || cacheInvalid)
                {
                    sciDelta = buyModifier;
                    sciCost = CalcPointCost(ref sciDelta, ResearchAndDevelopment.Instance.Science, "UpgradeScience", 0);
                }
                if (sciCost >= 0)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label((sciDelta > 1) ? Localizer.Format("#KCT_Upgrades_BuyPointsLabel", sciDelta) : LocalCache.str_Upgrades_BuyOnePointLabel); // "Buy " + sciDelta + " Points: " | "Buy 1 Point: "
                    bool canAfford = ResearchAndDevelopment.Instance.Science >= sciCost;
                    var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                    if (GUILayout.Button(Math.Round(sciCost, 0) + " " + LocalCache.btn_Upgrades_BuyPointsbyScience, style, GUILayout.ExpandWidth(false)) && canAfford) // Sci
                    {
                        ResearchAndDevelopment.Instance.AddScience(-(float)sciCost, TransactionReasons.None);
                        KCT_GameStates.PurchasedUpgrades[0] += sciDelta;

                        sciCost = -13;
                    }
                    GUILayout.EndHorizontal();
                }
            }

            if (KCT_Utilities.CurrentGameIsCareer())
            {
                if (fundsCost == -13 || cacheInvalid)
                {
                    fundsDelta = buyModifier;
                    fundsCost = CalcPointCost(ref fundsDelta, Funding.Instance.Funds, "UpgradeFunds", 1);
                }
                if (fundsCost >= 0)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label((fundsDelta > 1) ? Localizer.Format("#KCT_Upgrades_BuyPointsLabel", fundsDelta) : LocalCache.str_Upgrades_BuyOnePointLabel); // "Buy " + fundsDelta + " Points: " | "Buy 1 Point: "
                    bool canAfford = Funding.Instance.Funds >= fundsCost;
                    var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                    if (GUILayout.Button(Math.Round(fundsCost, 0) + " " + LocalCache.btn_Upgrades_BuyPointsbyFunds, style, GUILayout.ExpandWidth(false)) && canAfford) // Funds
                    {
                        KCT_Utilities.SpendFunds(fundsCost, TransactionReasons.None);
                        KCT_GameStates.PurchasedUpgrades[1] += fundsDelta;

                        fundsCost = -13;
                    }
                    GUILayout.EndHorizontal();
                }
            }

            availablePoints = upgrades - spentPoints;

            //TODO: Calculate the cost of resetting
            int ResetCost = (int)KCT_MathParsing.GetStandardFormulaValue("UpgradeReset", new Dictionary<string, string> { { "N", KCT_GameStates.UpgradesResetCounter.ToString() } });
            if (ResetCost >= 0)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_Upgrades_ResetUpgrades + " "); // "Reset Upgrades: "

                bool canAfford = (availablePoints >= ResetCost);
                var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                if (GUILayout.Button(Localizer.Format("#KCT_Upgrades_ResetUpgradesNeeds", ResetCost), style, GUILayout.ExpandWidth(false))) // ResetCost + " Points"
                {
                    if (spentPoints > 0 && canAfford) //you have to spend some points before resetting does anything
                    {
                        KCT_GameStates.ActiveKSC.VABUpgrades = new List<int>() { 0 };
                        KCT_GameStates.ActiveKSC.SPHUpgrades = new List<int>() { 0 };
                        KCT_GameStates.ActiveKSC.RDUpgrades = new List<int>() { 0, 0 };
                        KCT_GameStates.TechUpgradesTotal = 0;
                        foreach (KCT_KSC ksc in KCT_GameStates.KSCs)
                        {
                            ksc.RDUpgrades[1] = 0;
                        }
                        nodeRate = -13;
                        upNodeRate = -13;
                        researchRate = -13;
                        upResearchRate = -13;

                        KCT_GameStates.ActiveKSC.RecalculateBuildRates();
                        KCT_GameStates.ActiveKSC.RecalculateUpgradedBuildRates();

                        foreach (KCT_TechItem tech in KCT_GameStates.TechList)
                            tech.UpdateBuildRate(KCT_GameStates.TechList.IndexOf(tech));

                        KCT_GameStates.UpgradesResetCounter++;
                    }
                }
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalCache.Btn_VAB)) { upgradeWindowHolder = 0; upgradePosition.height = 1; } // "VAB"
            if (GUILayout.Button(LocalCache.Btn_SPH)) { upgradeWindowHolder = 1; upgradePosition.height = 1; } // "SPH"
            if (KCT_Utilities.CurrentGameHasScience() && GUILayout.Button(LocalCache.Btn_RD)) { upgradeWindowHolder = 2; upgradePosition.height = 1; } // "R&D"
            GUILayout.EndHorizontal();
            KCT_KSC KSC = KCT_GameStates.ActiveKSC;

            if (upgradeWindowHolder == 0) //VAB
            {
                DrawRateSection(KCT_BuildListVessel.ListType.VAB, KSC, KSC.VABUpgrades, KSC.VABRates);
            }

            if (upgradeWindowHolder == 1) //SPH
            {
                DrawRateSection(KCT_BuildListVessel.ListType.SPH, KSC, KSC.SPHUpgrades, KSC.SPHRates);
            }
            if (upgradeWindowHolder == 2) //R&D
            {
                int labelDelta = ((buyModifier < 0) ? availablePoints : buyModifier);
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_Upgrades_RDUpgrades); // "R&D Upgrades"
                GUILayout.Label(Localizer.Format("#KCT_Upgrades_RDUpgradesAddPoints", labelDelta), GUILayout.ExpandWidth(false)); // "+" + labelDelta + " Point" + (labelDelta == 1 ? "" : "s")
                GUILayout.EndHorizontal();

                if (researchRate == -13 || cacheInvalid)
                {
                    researchDelta = buyModifier < 0 ? availablePoints : buyModifier;
                    Dictionary<string, string> variables = new Dictionary<string, string>() { { "N", KSC.RDUpgrades[0].ToString() }, { "R", KCT_Utilities.BuildingUpgradeLevel(SpaceCenterFacility.ResearchAndDevelopment).ToString() } };
                    KCT_MathParsing.AddCrewVariables(variables);
                    researchRate = KCT_MathParsing.GetStandardFormulaValue("Research", variables);

                    variables["N"] = (KSC.RDUpgrades[0] + researchDelta).ToString();
                    upResearchRate = KCT_MathParsing.GetStandardFormulaValue("Research", variables);
                }

                if (researchRate >= 0)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(LocalCache.str_Upgrades_Research); // "Research"
                    GUILayout.Label(Localizer.Format("#KCT_Upgrades_researchRate", Math.Round(researchRate * 86400, 2))); // Math.Round(researchRate * 86400, 2) + " sci/86400 BP"
                    if (availablePoints > 0)
                    {
                        bool canAfford = (availablePoints >= researchDelta);
                        var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                        if (GUILayout.Button("+" + Math.Round((upResearchRate - researchRate) * 86400, 2), style, GUILayout.Width(KCT_UIScale.Px(45))) && canAfford)
                        {
                            KSC.RDUpgrades[0] += researchDelta;
                            researchRate = -13;
                        }
                    }
                    GUILayout.EndHorizontal();
                }

                double days = GameSettings.KERBIN_TIME ? 4 : 1;
                if (nodeRate == -13 || cacheInvalid)
                {
                    nodeDelta = buyModifier < 0 ? availablePoints : buyModifier;
                    nodeRate = KCT_MathParsing.ParseNodeRateFormula(0);
                    upNodeRate = KCT_MathParsing.ParseNodeRateFormula(0, 0, nodeDelta);
                }
                double sci = 86400 * nodeRate;

                double sciPerDay = sci / days;
                //days *= KCT_GameStates.timeSettings.NodeModifier;
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalCache.str_Upgrades_Develepment); // "Devel."
                bool usingPerYear = false;
                if (sciPerDay > 0.1)
                {
                    GUILayout.Label(Localizer.Format("#KCT_Upgrades_sciPerDay", Math.Round(sciPerDay * 1000) / 1000)); // Math.Round(sciPerDay * 1000) / 1000 + " sci/day"
                }
                else
                {
                    //Well, looks like we need sci/year instead
                    int daysPerYear = KSPUtil.dateTimeFormatter.Year / KSPUtil.dateTimeFormatter.Day;
                    GUILayout.Label(Localizer.Format("#KCT_Upgrades_sciPeryear", Math.Round(sciPerDay * daysPerYear * 1000) / 1000)); // Math.Round(sciPerDay * daysPerYear * 1000) / 1000 + " sci/yr"
                    usingPerYear = true;
                }
                if (upNodeRate != nodeRate && availablePoints > 0)
                {
                    bool everyKSCCanUpgrade = true;
                    foreach (KCT_KSC ksc in KCT_GameStates.KSCs)
                    {
                        if (upgrades - KCT_Utilities.TotalSpentUpgrades(ksc) <= 0)
                        {
                            everyKSCCanUpgrade = false;
                            break;
                        }
                    }
                    if (everyKSCCanUpgrade)
                    {
                        double upSciPerDay = 86400 * upNodeRate / days;
                        string buttonText = Localizer.Format("#KCT_Upgrades_sciPerDay", Math.Round(1000 * upSciPerDay) / 1000); // Math.Round(1000 * upSciPerDay) / 1000 + " sci/day"
                        if (usingPerYear)
                        {
                            int daysPerYear = KSPUtil.dateTimeFormatter.Year / KSPUtil.dateTimeFormatter.Day;
                            buttonText = Localizer.Format("#KCT_Upgrades_sciPeryear", Math.Round(upSciPerDay * daysPerYear * 1000) / 1000); // Math.Round(upSciPerDay * daysPerYear * 1000) / 1000 + " sci/yr"
                        }
                        bool canAfford = (availablePoints >= nodeDelta);
                        var style = canAfford ? GUI.skin.button : GetCannotAffordStyle();
                        if (GUILayout.Button(buttonText, style, GUILayout.ExpandWidth(false)) && canAfford)
                        {
                            KCT_GameStates.TechUpgradesTotal += nodeDelta;
                            foreach (KCT_KSC ksc in KCT_GameStates.KSCs)
                                ksc.RDUpgrades[1] = KCT_GameStates.TechUpgradesTotal;

                            nodeRate = -13;
                            upNodeRate = -13;

                            foreach (KCT_TechItem tech in KCT_GameStates.TechList)
                            {
                                tech.UpdateBuildRate(KCT_GameStates.TechList.IndexOf(tech));
                            }
                        }
                    }
                }
                GUILayout.EndHorizontal();
                
            }
            if (GUILayout.Button(LocalCache.Btn_Close)) // "Close"
            {
                showUpgradeWindow = false;
                if (!PrimarilyDisabled)
                {
                    //showBuildList = true;
                    //if (KCT_Events.instance.KCTButtonStock != null)
                    //    KCT_Events.instance.KCTButtonStock.SetTrue();
                    if (KCT_GameStates.toolbarControl != null)
                        KCT_GameStates.toolbarControl.SetTrue();
                    //else
                        showBuildList = true;
                }
            }
            GUILayout.EndVertical();
            if (!Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2))
                GUI.DragWindow();
        }

        public static void ResetFormulaRateHolders()
        {
            fundsCost = -13;
            sciCost = -13;
            nodeRate = -13;
            upNodeRate = -13;
            researchRate = -13;
            upResearchRate = -13;
            costOfNewLP = -13;
        }

        public static void DrawDismantlePadWindow(int windowID)
        {
            GUILayout.BeginVertical();
            GUILayout.Label(LocalCache.str_Dismantlepad_dismantleTip); // "Are you sure you want to dismantle the currently selected launch pad? This cannot be undone!"
            GUILayout.BeginHorizontal();

            if (GUILayout.Button(LocalCache.Btn_Yes)) // "Yes"
            {
                if (KCT_GameStates.ActiveKSC.LaunchPadCount < 2) return;

                KCT_LaunchPad lpToDel = KCT_GameStates.ActiveKSC.ActiveLPInstance;
                if (!lpToDel.Delete(out string err))
                {
                    ScreenMessages.PostScreenMessage(LocalCache.str_Dismantlepad_PrefixFailedScreenMsg + " " + err, 5f, ScreenMessageStyle.UPPER_CENTER); // Dismantle failed:
                }

                showDismantlePad = false;
                showBuildList = true;
            }

            if (GUILayout.Button(LocalCache.Btn_No)) // "No"
            {
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                showDismantlePad = false;
                showBuildList = true;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            CenterWindow(ref centralWindowPosition);
        }

        private static string newName = "";
        private static bool renamingLaunchPad = false;
        public static void DrawRenameWindow(int windowID)
        {
            GUILayout.BeginVertical();
            GUILayout.Label(LocalCache.str_NewLaunchPadName); // "Name:"
            newName = GUILayout.TextField(newName);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalCache.Btn_Save)) // "Save"
            {
                if (!renamingLaunchPad)
                {
                    KCT_BuildListVessel b = KCT_Utilities.FindBLVesselByID(IDSelected);
                    b.shipName = newName; //Change the name from our point of view
                    b.shipNode.SetValue("ship", newName);
                }
                else
                {
                    KCT_LaunchPad lp = KCT_GameStates.ActiveKSC.ActiveLPInstance;
                    lp.Rename(newName);
                }
                showRename = false;
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                showBuildList = true;
            }
            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                showRename = false;
                showBuildList = true;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            CenterWindow(ref centralWindowPosition);
        }

        private static int selectedPadIdx = 0;
        private static string[] padLvlOptions = null;
        private static double[] padCosts = null;

        public static void DrawNewPadWindow(int windowID)
        {
            if (padCosts == null || padLvlOptions == null)
            {
                LoadPadNamesAndCosts();
            }

            GUILayout.BeginVertical();
            GUILayout.Label(LocalCache.str_NewLaunchPadName); // "Name:"
            newName = GUILayout.TextField(newName);

            GUILayout.Label(LocalCache.str_NewLaunchPad_Level); // "Pad level:"
            selectedPadIdx = GUILayout.SelectionGrid(selectedPadIdx, padLvlOptions, 1);

            double curPadCost = padCosts[selectedPadIdx];
            double curPadBuildTime = KCT_UpgradingBuilding.CalculateBuildTime(curPadCost, SpaceCenterFacility.LaunchPad);
            string sBuildTime = KSPUtil.PrintDateDelta(curPadBuildTime, true);

            GUILayout.Label(Localizer.Format("#KCT_NewlaunchPad_calculateMsg", $"{Math.Round(curPadCost, 2):N}", sBuildTime)); //$"It will cost {Math.Round(curPadCost, 2):N} funds to build the new launchpad. " + $"Estimated construction time is {sBuildTime}. Would you like to build it?"

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalCache.Btn_Yes)) // "Yes"
            {
                if (string.IsNullOrEmpty(newName))
                {
                    ScreenMessages.PostScreenMessage(LocalCache.str_NewlaunchPad_ScreenMsg_AskName); // "Enter a name for the new launchpad"
                    return;
                }

                for (int i = 0; i < KCT_GameStates.ActiveKSC.LaunchPads.Count; i++)
                {
                    var lp = KCT_GameStates.ActiveKSC.LaunchPads[i];
                    if (string.Equals(lp.name, newName, StringComparison.OrdinalIgnoreCase))
                    {
                        ScreenMessages.PostScreenMessage(LocalCache.str_NewlaunchPad_ScreenMsg_NameExists); // "Another launchpad with the same name already exists"
                        return;
                    }
                }

                showNewPad = false;
                centralWindowPosition.height = 1;
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                showBuildList = true;

                if (!KCT_Utilities.CurrentGameIsCareer())
                {
                    KCTDebug.Log("Building new launchpad!");
                    KCT_GameStates.ActiveKSC.LaunchPads.Add(new KCT_LaunchPad(newName, selectedPadIdx));
                }
                else if (Funding.CanAfford((float)curPadCost))
                {
                    KCTDebug.Log("Building new launchpad!");
                    //take the funds
                    KCT_Utilities.SpendFunds(curPadCost, TransactionReasons.StructureConstruction);
                    //create new launchpad at level -1
                    KCT_GameStates.ActiveKSC.LaunchPads.Add(new KCT_LaunchPad(newName, -1));
                    //create new upgradeable
                    KCT_UpgradingBuilding newPad = new KCT_UpgradingBuilding();
                    newPad.facilityType = SpaceCenterFacility.LaunchPad;
                    newPad.id = KCT_LaunchPad.LPID;
                    newPad.isLaunchpad = true;
                    newPad.launchpadID = KCT_GameStates.ActiveKSC.LaunchPads.Count - 1;
                    newPad.upgradeLevel = selectedPadIdx;
                    newPad.currentLevel = -1;
                    newPad.cost = curPadCost;
                    newPad.SetBP(curPadCost);
                    newPad.commonName = newName;
                    try
                    {
                        KCT_Events.onFacilityUpgradeQueued?.Fire(newPad);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogException(ex);
                    }
                    KCT_GameStates.ActiveKSC.KSCTech.Add(newPad);
                }
                else
                {
                    ScreenMessages.PostScreenMessage(LocalCache.str_NewlaunchPad_ScreenMsg_NotFunds); // "Not enough funds to build this launchpad."
                }

                padCosts = null;
                padLvlOptions = null;
                costOfNewLP = -13;
            }
            if (GUILayout.Button(LocalCache.Btn_No)) // "No"
            {
                centralWindowPosition.height = 1;
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                padCosts = null;
                padLvlOptions = null;
                showNewPad = false;
                showBuildList = true;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            CenterWindow(ref centralWindowPosition);
        }

        private static void LoadPadNamesAndCosts()
        {
            KCT_LaunchPad lp = KCT_GameStates.ActiveKSC.ActiveLPInstance;
            var list = lp.GetUpgradeableFacilityReferences();
            var upgdFacility = list[0];
            var padUpgdLvls = upgdFacility.UpgradeLevels;

            padLvlOptions = new string[padUpgdLvls.Length];
            padCosts = new double[padUpgdLvls.Length];

            for (int i = 0; i < padUpgdLvls.Length; i++)
            {
                float limit = GameVariables.Instance.GetCraftMassLimit((float)i / (float)upgdFacility.MaxLevel, true);
                var sLimit = limit == float.MaxValue ? LocalCache.str_NewlaunchPad_Level_unlimited : Localizer.Format("#KCT_NewlaunchPad_Level_limited", limit); // "unlimited" | $"max {limit} tons"
                padLvlOptions[i] = Localizer.Format("#KCT_NewlaunchPad_Level_sum", i + 1, sLimit); // $"Level {i + 1} ({sLimit})"

                if (i > 0)
                {
                    var lvl = padUpgdLvls[i];
                    padCosts[i] = padCosts[i - 1] + lvl.levelCost;
                }
                else
                {
                    // Use the KCT formula for determining the cost of first level
                    padCosts[0] = costOfNewLP;
                }
            }
        }

        public static void DrawFirstRun(int windowID)
        {
            if (centralWindowPosition.width != KCT_UIScale.Px(200))
            {
                centralWindowPosition.Set((Screen.width - KCT_UIScale.Px(200)) / 2, (Screen.height - KCT_UIScale.Px(100)) / 2, KCT_UIScale.Px(200), KCT_UIScale.Px(100));
            }
            GUILayout.BeginVertical();
            GUILayout.Label(LocalCache.WelcomeMsg); // "Welcome to KCT! Follow the steps below to get set up."

            if (GUILayout.Button(LocalCache.Btn_PresetChoose)) // "1 - Choose a Preset"
            {
                //showFirstRun = false;
                centralWindowPosition.height = 1;
                centralWindowPosition.width = KCT_UIScale.Px(150);
                ShowSettings();
                //showSettings = true;
            }
            if (!PrimarilyDisabled && KCT_Utilities.TotalUpgradePoints() > 0)
            {
                if (GUILayout.Button(LocalCache.Btn_SpendUpgrades)) // "2 - Spend Upgrades"
                {
                    showFirstRun = false;
                    centralWindowPosition.height = 1;
                    centralWindowPosition.width = KCT_UIScale.Px(150);
                    showUpgradeWindow = true;
                }
            }
            else
            {
                if (GUILayout.Button(LocalCache.Btn_CloseWindow)) // "2 - Close Window"
                {
                    showFirstRun = false;
                    centralWindowPosition.height = 1;
                    centralWindowPosition.width = KCT_UIScale.Px(150);
                }
            }

            GUILayout.EndVertical();
            if (!Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2))
                GUI.DragWindow();
        }

        private static string sKscDistance = "500";
        private static string sKscAzimuth = "90";
        private static string sAltitude = "10000";
        private static string sAzimuth = "270";
        private static string sVelocity = "180";
        private static string errorMsg;
        private static AirlaunchParams airlaunchParams;

        public static void DrawAirlaunchWindow(int windowID)
        {
            if (airlaunchParams == null)
            {
                airlaunchParams = new AirlaunchParams();
                var lvl = AirlaunchTechLevel.GetCurrentLevel();
                if (lvl != null)
                {
                    sKscDistance = (lvl.MaxKscDistance / 1000).ToString();
                    sAltitude = lvl.MaxAltitude.ToString();
                    sVelocity = lvl.MaxVelocity.ToString();
                }
            }

            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();
            GUILayout.Label( LocalCache.str_Airlaunch_DistanceFromKSC + " ", GUILayout.ExpandWidth(true)); // Distance from Space Center:
            sKscDistance = GUILayout.TextField(sKscDistance, GUILayout.MaxWidth(KCT_UIScale.Px(70f)));
            GUILayout.Label("km", GUILayout.Width(KCT_UIScale.Px(25f)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Airlaunch_AzimuthFromKSC + " ", GUILayout.ExpandWidth(true)); // Azimuth from Space Center:
            sKscAzimuth = GUILayout.TextField(sKscAzimuth, GUILayout.MaxWidth(KCT_UIScale.Px(70f)));
            GUILayout.Label("°", GUILayout.Width(KCT_UIScale.Px(25f)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Airlaunch_LaunchAzimuth + " ", GUILayout.ExpandWidth(true)); // Launch azimuth:
            sAzimuth = GUILayout.TextField(sAzimuth, GUILayout.MaxWidth(KCT_UIScale.Px(70f)));
            GUILayout.Label("°", GUILayout.Width(KCT_UIScale.Px(25f)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Airlaunch_AltitudeFromSL + " ", GUILayout.ExpandWidth(true)); // Altitude from SL:
            sAltitude = GUILayout.TextField(sAltitude, GUILayout.MaxWidth(KCT_UIScale.Px(70f)));
            GUILayout.Label("m", GUILayout.Width(KCT_UIScale.Px(25f)));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalCache.str_Airlaunch_Velocity + " ", GUILayout.ExpandWidth(true)); // Velocity:
            sVelocity = GUILayout.TextField(sVelocity, GUILayout.MaxWidth(KCT_UIScale.Px(70f)));
            GUILayout.Label("m/s", GUILayout.Width(KCT_UIScale.Px(25f)));
            GUILayout.EndHorizontal();

            if (errorMsg != null)
            {
                if (orangeText == null)
                {
                    orangeText = new GUIStyle(GUI.skin.label);
                    orangeText.normal.textColor = XKCDColors.Orange;
                }

                GUILayout.Label(errorMsg, orangeText);
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalCache.btn_Launch)) // "Launch"
            {
                try
                {
                    airlaunchParams.KCTVesselId = KCT_GameStates.launchedVessel.id;
                    airlaunchParams.Altitude = double.Parse(sAltitude);
                    airlaunchParams.Velocity = double.Parse(sVelocity);
                    airlaunchParams.LaunchAzimuth = double.Parse(sAzimuth);
                    airlaunchParams.KscDistance = double.Parse(sKscDistance) * 1000;
                    airlaunchParams.KscAzimuth = double.Parse(sKscAzimuth);

                    bool valid = airlaunchParams.Validate(out errorMsg);
                    if (valid)
                    {
                        errorMsg = null;
                        KCT_GameStates.AirlaunchParams = airlaunchParams;

                        var b = KCT_GameStates.launchedVessel;
                        if (!IsCrewable(b.ExtractedParts))
                        {
                            b.Launch();
                        }
                        else
                        {
                            showAirlaunch = false;
                            if (KCT_GameStates.toolbarControl != null)
                            {
                                KCT_GameStates.toolbarControl.SetFalse();
                            }
                            centralWindowPosition.height = 1;
                            AssignInitialCrew();
                            showShipRoster = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                    Debug.LogError(ex.ToString());
                }
            }
            if (GUILayout.Button(LocalCache.Btn_Cancel)) // "Cancel"
            {
                centralWindowPosition.width = KCT_UIScale.Px(150);
                centralWindowPosition.x = (Screen.width - KCT_UIScale.Px(150)) / 2;
                showAirlaunch = false;
                showBuildList = true;
                errorMsg = null;
            }
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
            CenterWindow(ref centralWindowPosition);
        }

        public static void CenterWindow(ref Rect window)
        {
            window.x = (float)((Screen.width - window.width) / 2.0);
            window.y = (float)((Screen.height - window.height) / 2.0);
        }

        /// <summary>
        /// Clamps a window to the screen
        /// </summary>
        /// <param name="window">The window Rect</param>
        /// <param name="strict">If true, none of the window can go past the edge.
        /// If false, half the window can. Defaults to false.</param>
        public static void ClampWindow(ref Rect window, bool strict = false)
        {
            if (strict)
            {
                if (window.x < 0)
                    window.x = 0;
                if (window.x + window.width > Screen.width)
                    window.x = Screen.width - window.width;

                if (window.y < 0)
                    window.y = 0;
                if (window.y + window.height > Screen.height)
                    window.y = Screen.height - window.height;
            }
            else
            {
                float halfW = window.width / 2;
                float halfH = window.height / 2;
                if (window.x + halfW < 0)
                    window.x = -halfW;
                if (window.x + halfW > Screen.width)
                    window.x = Screen.width - halfW;

                if (window.y + halfH < 0)
                    window.y = -halfH;
                if (window.y + halfH > Screen.height)
                    window.y = Screen.height - halfH;
            }
        }
    }

    public class GUIPosition
    {
        [Persistent] public string guiName;
        [Persistent] public float xPos, yPos;
        [Persistent] public bool visible;

        public GUIPosition() { }
        public GUIPosition(string name, float x, float y, bool vis)
        {
            guiName = name;
            xPos = x;
            yPos = y;
            visible = vis;
        }
    }

    public class GUIDataSaver
    {
        protected String filePath = KSPUtil.ApplicationRootPath + "GameData/KerbalConstructionTime/PluginData/KCT_Windows.txt";
        [Persistent] GUIPosition editorPositionSaved, buildListPositionSaved;
        public void Save()
        {
            buildListPositionSaved = new GUIPosition("buildList", KCT_GUI.buildListWindowPosition.x, KCT_GUI.buildListWindowPosition.y, KCT_GameStates.showWindows[0]);
            editorPositionSaved = new GUIPosition("editor", KCT_GUI.editorWindowPosition.x, KCT_GUI.editorWindowPosition.y, KCT_GameStates.showWindows[1]);

            ConfigNode cnTemp = ConfigNode.CreateConfigFromObject(this, new ConfigNode());
            cnTemp.Save(filePath);
        }

        public void Load()
        {
            if (!System.IO.File.Exists(filePath))
                return;

            ConfigNode cnToLoad = ConfigNode.Load(filePath);
            ConfigNode.LoadObjectFromConfig(this, cnToLoad);

            KCT_GUI.buildListWindowPosition.x = buildListPositionSaved.xPos;
            KCT_GUI.buildListWindowPosition.y = buildListPositionSaved.yPos;
            KCT_GameStates.showWindows[0] = buildListPositionSaved.visible;

            KCT_GUI.editorWindowPosition.x = editorPositionSaved.xPos;
            KCT_GUI.editorWindowPosition.y = editorPositionSaved.yPos;
            KCT_GameStates.showWindows[1] = editorPositionSaved.visible;
        }
    }
}
/*
Copyright (C) 2018  Michael Marvin, Zachary Eck

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <http://www.gnu.org/licenses/>.
*/
