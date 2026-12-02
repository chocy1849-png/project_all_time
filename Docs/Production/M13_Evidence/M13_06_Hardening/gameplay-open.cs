var modal = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNBacklogModal>();
var owner = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNConvenienceModalController>();
var session = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNDialogueSessionState>();
var presentation = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Presentation.VNPresentationController>();
var bar = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNQuickControlBar>();
var quick = (UnityEngine.UI.Button)new UnityEditor.SerializedObject(bar).FindProperty("backlogButton").objectReferenceValue;
var eventSystem = UnityEngine.EventSystems.EventSystem.current;
var history = session.Backlog;
var append = history.GetType().GetMethod("Append", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
var before = new { session.CurrentLineId, session.CurrentPresentationOccurrence, history.Count, session.OptionsActive };
eventSystem.SetSelectedGameObject(quick.gameObject);
UnityEngine.EventSystems.ExecuteEvents.Execute(quick.gameObject, new UnityEngine.EventSystems.PointerEventData(eventSystem),
    UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
if (!modal.IsOpen || owner.ActiveModal != ProjectAllTime.VN.Dialogue.VNConvenienceModalKind.Backlog)
    throw new InvalidOperationException("Quick control did not open Backlog.");
eventSystem.SetSelectedGameObject(null);
var scroll = modal.GetComponentInChildren<UnityEngine.UI.ScrollRect>();
var target = System.IO.Path.GetFullPath("C:/Dev/project_all_time/Temp/M1306Hardening/Gameplay_Open_900.png");
ScreenCapture.CaptureScreenshot(target);
return new { before, current = session.CurrentLineId, target, Screen.width, Screen.height };
