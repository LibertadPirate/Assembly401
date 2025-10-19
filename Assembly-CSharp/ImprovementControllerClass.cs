using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Hideout;

// Token: 0x020013C0 RID: 5056
public class ImprovementControllerClass : GInterface229
{
	// Token: 0x0600A1EA RID: 41450 RVA: 0x004E7260 File Offset: 0x004E5460
	public void SetImprovements(AreaData area)
	{
		if (!area.Enabled)
		{
			return;
		}
		this.List_0.Add(area);
		foreach (KeyValuePair<int, Stage> keyValuePair in area.Template.Stages)
		{
			int num;
			Stage stage;
			keyValuePair.Deconstruct(out num, out stage);
			foreach (GClass2427 item in stage.Improvements)
			{
				this.List_1.Add(item);
			}
		}
	}

	// Token: 0x0600A1EB RID: 41451 RVA: 0x004E731C File Offset: 0x004E551C
	public void SetImprovementDataset(Dictionary<string, HideoutImprovementsDataClass> improvements)
	{
		if (improvements != null)
		{
			foreach (KeyValuePair<string, HideoutImprovementsDataClass> keyValuePair in improvements)
			{
				string text;
				HideoutImprovementsDataClass hideoutImprovementsDataClass;
				keyValuePair.Deconstruct(out text, out hideoutImprovementsDataClass);
				string key = text;
				HideoutImprovementsDataClass value = hideoutImprovementsDataClass;
				this.Dictionary_0.Add(key, value);
			}
		}
		this.UpdateImprovements();
	}

	// Token: 0x0600A1EC RID: 41452 RVA: 0x004E738C File Offset: 0x004E558C
	public void UpdateImprovementDataset(Dictionary<string, HideoutImprovementsDataClass> improvements)
	{
		foreach (KeyValuePair<string, HideoutImprovementsDataClass> keyValuePair in improvements)
		{
			string text;
			HideoutImprovementsDataClass hideoutImprovementsDataClass;
			keyValuePair.Deconstruct(out text, out hideoutImprovementsDataClass);
			string id = text;
			HideoutImprovementsDataClass improvement = hideoutImprovementsDataClass;
			this.UpdateImprovementData(id, improvement);
		}
		this.UpdateImprovements();
	}

	// Token: 0x0600A1ED RID: 41453 RVA: 0x001E390B File Offset: 0x001E1B0B
	public void UpdateImprovementData(string id, HideoutImprovementsDataClass improvement)
	{
		if (this.Dictionary_0.ContainsKey(id))
		{
			this.Dictionary_0.Remove(id);
		}
		this.Dictionary_0.Add(id, improvement);
	}

	// Token: 0x0600A1EE RID: 41454 RVA: 0x004E73F4 File Offset: 0x004E55F4
	public void UpdateImprovements()
	{
		foreach (GClass2427 improvement in this.List_1)
		{
			this.UpdateImprovement(improvement);
		}
		foreach (AreaData areaData in this.List_0)
		{
			areaData.SetImprovements();
		}
	}

	// Token: 0x0600A1EF RID: 41455 RVA: 0x004E7488 File Offset: 0x004E5688
	public void UpdateImprovement(GClass2427 improvement)
	{
		HideoutImprovementsDataClass value;
		if (this.Dictionary_0.TryGetValue(improvement.Id, out value))
		{
			improvement.UpdateData(value);
			return;
		}
		improvement.ClearData();
	}

	// Token: 0x0600A1F0 RID: 41456 RVA: 0x004E74B8 File Offset: 0x004E56B8
	public void Update(float deltaTime)
	{
		Dictionary<string, HideoutImprovementsDataClass> dictionary = new Dictionary<string, HideoutImprovementsDataClass>();
		foreach (KeyValuePair<string, HideoutImprovementsDataClass> keyValuePair in this.Dictionary_0)
		{
			string text;
			HideoutImprovementsDataClass hideoutImprovementsDataClass;
			keyValuePair.Deconstruct(out text, out hideoutImprovementsDataClass);
			string key = text;
			HideoutImprovementsDataClass hideoutImprovementsDataClass2 = hideoutImprovementsDataClass;
			if (!hideoutImprovementsDataClass2.Completed && hideoutImprovementsDataClass2.CompleteTimestamp < EFTDateTimeClass.UtcNowUnixInt)
			{
				dictionary.Add(key, new HideoutImprovementsDataClass
				{
					Completed = true,
					CompleteTimestamp = hideoutImprovementsDataClass2.CompleteTimestamp
				});
			}
		}
		if (dictionary.Any<KeyValuePair<string, HideoutImprovementsDataClass>>())
		{
			this.UpdateImprovementDataset(dictionary);
		}
	}

	// Token: 0x040083EC RID: 33772
	[NonSerialized]
	public List<AreaData> List_0 = new List<AreaData>();

	// Token: 0x040083ED RID: 33773
	[NonSerialized]
	public List<GClass2427> List_1 = new List<GClass2427>();

	// Token: 0x040083EE RID: 33774
	[NonSerialized]
	public Dictionary<string, HideoutImprovementsDataClass> Dictionary_0 = new Dictionary<string, HideoutImprovementsDataClass>();
}
