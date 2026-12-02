var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var bar = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNQuickControlBar>(FindObjectsInactive.Include);
var saves = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.SaveLoad.VNSaveLoadController>(FindObjectsInactive.Include);
var root = Environment.GetEnvironmentVariable("PROJECT_ALL_TIME_TEST_ROOT"); if (!string.IsNullOrEmpty(root)) root = System.IO.Path.GetFullPath(root);
if (scene.path != "Assets/_Project/Scenes/VN_Main.unity" || string.IsNullOrEmpty(root) ||
    saves.Repository == null || !saves.Repository.StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
    !new ProjectAllTime.VN.Settings.VNSettingsRepository().StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
    !new ProjectAllTime.VN.MetaProgress.VNMetaProgressRepository().StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Scene or storage isolation could not be verified.");
Application.runInBackground = true;
var buttons = UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
var asm=typeof(UnityEditor.EditorWindow).Assembly;
var view=UnityEditor.EditorWindow.GetWindow(asm.GetType("UnityEditor.GameView"));
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
var singleton=typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(asm.GetType("UnityEditor.GameViewSizes"));
var sizes=singleton.GetProperty("instance").GetValue(null);
var group=sizes.GetType().GetMethod("GetGroup").Invoke(sizes,new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
void Size(int w,int h) {
    var size=System.Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),(object)w,h,"Records matrix "+h});
    group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
    var count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);
    view.GetType().GetProperty("selectedSizeIndex",flags).SetValue(view,count-1);
    view.Repaint();
}
var index=0;
Size(1600,900);
buttons.Single(b => b.name == "NewGameButton" && b.gameObject.activeInHierarchy).onClick.Invoke();
return "Starting isolated production dialogue at 1600×900";
