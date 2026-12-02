var modal=UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNBacklogModal>();
var row=modal.GetComponentInChildren<ProjectAllTime.VN.Dialogue.VNBacklogItem>(true);
var text=row.transform.Find("DialogueText").GetComponent<TMPro.TMP_Text>();
var method=row.GetType().GetMethod("Place",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
var result=new List<object>();
foreach(var source in new[]{"FIRST "+string.Concat(Enumerable.Repeat("한글 English p y ",25))+"\nONE","Short 교체","SECOND "+new string('p',140)+"\nTWO"}) {
 row.gameObject.SetActive(true);
 row.Bind(new ProjectAllTime.VN.Dialogue.VNBacklogEntry("repeat","진희",source),true);
 method.Invoke(row,new object[]{0f,source.StartsWith("SECOND")?980f:1543.2f});
 text.ForceMeshUpdate(true,true);
 var actual=new string(text.textInfo.characterInfo.Take(text.textInfo.characterCount).Where(x=>x.isVisible).Select(x=>x.character).ToArray());
 result.Add(new {length=source.Length, same=string.Concat(source.Where(x=>!char.IsWhiteSpace(x)))==actual, actualLength=actual.Length});
}
return result;
