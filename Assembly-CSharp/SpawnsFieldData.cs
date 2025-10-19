using System;
using TMPro;
using UnityEngine;

// Token: 0x02000803 RID: 2051
public class SpawnsFieldData : MonoBehaviour
{
	// Token: 0x0600432D RID: 17197 RVA: 0x00378954 File Offset: 0x00376B54
	public void UpdateView(GStruct11 spawn)
	{
		string text = (spawn.SpawnBundlesWait == 0) ? string.Empty : ("(" + spawn.SpawnBundlesWait.ToString() + ")");
		this._aliveField.text = string.Concat(new string[]
		{
			"Alive:",
			spawn.Alive.ToString(),
			" Delay:",
			spawn.Delayed.ToString(),
			" waitBE:",
			spawn.ProfileWait.ToString(),
			text,
			" Spawning:",
			spawn.SpawnProcess.ToString(),
			" Hour:",
			spawn.Hour.ToString()
		});
		this._groupsField.text = ((spawn.DelayDebugModels == null || spawn.DelayDebugModels.Length == 0) ? "No delay" : string.Join<GStruct23>("\n", spawn.DelayDebugModels));
	}

	// Token: 0x040036FE RID: 14078
	[SerializeField]
	private TextMeshProUGUI _aliveField;

	// Token: 0x040036FF RID: 14079
	[SerializeField]
	private TextMeshProUGUI _groupsField;
}
