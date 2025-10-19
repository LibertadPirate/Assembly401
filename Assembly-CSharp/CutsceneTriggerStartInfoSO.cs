using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000561 RID: 1377
[CreateAssetMenu(fileName = "CutsceneTriggerStartInfoSO", menuName = "ScriptableObjects/CutsceneTriggerStartInfoSO")]
public class CutsceneTriggerStartInfoSO : ScriptableObject
{
	// Token: 0x1700079A RID: 1946
	// (get) Token: 0x06002C9B RID: 11419 RVA: 0x001945B1 File Offset: 0x001927B1
	public static CutsceneTriggerStartInfoSO Instance
	{
		get
		{
			if (CutsceneTriggerStartInfoSO.cutsceneTriggerStartInfoSO_0 == null)
			{
				CutsceneTriggerStartInfoSO.cutsceneTriggerStartInfoSO_0 = Resources.Load<CutsceneTriggerStartInfoSO>("CutsceneTriggerStartInfoSO");
				CutsceneTriggerStartInfoSO.cutsceneTriggerStartInfoSO_0.method_0();
			}
			return CutsceneTriggerStartInfoSO.cutsceneTriggerStartInfoSO_0;
		}
	}

	// Token: 0x06002C9C RID: 11420 RVA: 0x00327890 File Offset: 0x00325A90
	public void method_0()
	{
		this.dictionary_0.Clear();
		foreach (CutsceneTriggerStartInfoSO.SceneCutscenesInfoRelation sceneCutscenesInfoRelation in this.infoByScenes)
		{
			if (!this.dictionary_0.ContainsKey(sceneCutscenesInfoRelation.sceneName))
			{
				this.dictionary_0[sceneCutscenesInfoRelation.sceneName] = new Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>();
			}
			foreach (CutsceneTriggerStartInfoSO.CutsceneIDWithStartValues cutsceneIDWithStartValues in sceneCutscenesInfoRelation.cutsceneTriggersStartInfo)
			{
				this.dictionary_0[sceneCutscenesInfoRelation.sceneName].Add(cutsceneIDWithStartValues.cutsceneID, cutsceneIDWithStartValues.startValues);
			}
		}
		this.dictionary_1.Clear();
		foreach (CutsceneTriggerStartInfoSO.SceneCutscenesInfoRelation sceneCutscenesInfoRelation2 in this.infoByScenes)
		{
			int hashCode = sceneCutscenesInfoRelation2.sceneName.GetHashCode();
			if (!this.dictionary_1.ContainsKey(hashCode))
			{
				this.dictionary_1[hashCode] = new Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>();
			}
			foreach (CutsceneTriggerStartInfoSO.CutsceneIDWithStartValues cutsceneIDWithStartValues2 in sceneCutscenesInfoRelation2.cutsceneTriggersStartInfo)
			{
				this.dictionary_1[hashCode].Add(cutsceneIDWithStartValues2.cutsceneID, cutsceneIDWithStartValues2.startValues);
			}
		}
	}

	// Token: 0x06002C9D RID: 11421 RVA: 0x00327A4C File Offset: 0x00325C4C
	public CutsceneTriggerStartInfoSO.StartPlayerValues GetPlayerStartInfo(string sceneName, int cutsceneID)
	{
		Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues> dictionary;
		CutsceneTriggerStartInfoSO.StartPlayerValues result;
		if (this.dictionary_0.TryGetValue(sceneName, out dictionary) && dictionary.TryGetValue(cutsceneID, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06002C9E RID: 11422 RVA: 0x00327A78 File Offset: 0x00325C78
	public CutsceneTriggerStartInfoSO.StartPlayerValues GetPlayerStartInfo(int sceneNameHash, int cutsceneID)
	{
		Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues> dictionary;
		CutsceneTriggerStartInfoSO.StartPlayerValues result;
		if (this.dictionary_1.TryGetValue(sceneNameHash, out dictionary) && dictionary.TryGetValue(cutsceneID, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x040023BF RID: 9151
	private static CutsceneTriggerStartInfoSO cutsceneTriggerStartInfoSO_0;

	// Token: 0x040023C0 RID: 9152
	[SerializeField]
	private List<CutsceneTriggerStartInfoSO.SceneCutscenesInfoRelation> infoByScenes = new List<CutsceneTriggerStartInfoSO.SceneCutscenesInfoRelation>();

	// Token: 0x040023C1 RID: 9153
	private Dictionary<string, Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>> dictionary_0 = new Dictionary<string, Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>>();

	// Token: 0x040023C2 RID: 9154
	private Dictionary<int, Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>> dictionary_1 = new Dictionary<int, Dictionary<int, CutsceneTriggerStartInfoSO.StartPlayerValues>>();

	// Token: 0x02002343 RID: 9027
	[Serializable]
	public class SceneCutscenesInfoRelation
	{
		// Token: 0x0400D391 RID: 54161
		public string sceneName;

		// Token: 0x0400D392 RID: 54162
		public List<CutsceneTriggerStartInfoSO.CutsceneIDWithStartValues> cutsceneTriggersStartInfo = new List<CutsceneTriggerStartInfoSO.CutsceneIDWithStartValues>();
	}

	// Token: 0x02002344 RID: 9028
	[Serializable]
	public class CutsceneIDWithStartValues
	{
		// Token: 0x0400D393 RID: 54163
		public int cutsceneID;

		// Token: 0x0400D394 RID: 54164
		public CutsceneTriggerStartInfoSO.StartPlayerValues startValues;
	}

	// Token: 0x02002345 RID: 9029
	[Serializable]
	public class StartPlayerValues
	{
		// Token: 0x0400D395 RID: 54165
		public Vector3 startPosition;

		// Token: 0x0400D396 RID: 54166
		public Vector3 startViewDirection;

		// Token: 0x0400D397 RID: 54167
		public float startPlayerPosLevel;

		// Token: 0x0400D398 RID: 54168
		public bool needToProneAtStart;

		// Token: 0x0400D399 RID: 54169
		public Vector3 cutsceneEndPlayerPos;
	}
}
