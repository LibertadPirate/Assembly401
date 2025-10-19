using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C1D RID: 7197
[JsonObject(MemberSerialization.OptIn)]
public class GClass3601
{
	// Token: 0x17002588 RID: 9608
	// (get) Token: 0x0600DA47 RID: 55879 RVA: 0x0020880B File Offset: 0x00206A0B
	// (set) Token: 0x0600DA48 RID: 55880 RVA: 0x00208813 File Offset: 0x00206A13
	public GClass3665 DialogTemplate { get; set; }

	// Token: 0x17002589 RID: 9609
	// (get) Token: 0x0600DA49 RID: 55881 RVA: 0x0020881C File Offset: 0x00206A1C
	public IReadOnlyList<GClass3615> Lines
	{
		get
		{
			return this.List_3;
		}
	}

	// Token: 0x0600DA4A RID: 55882 RVA: 0x005802A4 File Offset: 0x0057E4A4
	[JsonConstructor]
	public GClass3601([JsonProperty("id")] MongoID id, [JsonProperty("traderId")] MongoID traderID, [JsonProperty("name")] string name, [JsonProperty("nodes")] List<GClass3615> nodes, [JsonProperty("connections")] List<GClass3600> connections)
	{
		this.Id = id;
		this.TraderID = traderID;
		this.Name = name;
		this.List_0 = nodes;
		this.List_1 = connections;
		this.method_0();
		this.method_1();
	}

	// Token: 0x0600DA4B RID: 55883 RVA: 0x00580314 File Offset: 0x0057E514
	public void method_0()
	{
		foreach (GClass3615 gclass in this.List_0)
		{
			this.Dictionary_0[gclass.ID] = gclass;
			if (gclass.IsSplitter)
			{
				this.List_2.Add(gclass);
			}
			else
			{
				this.List_3.Add(gclass);
			}
		}
		foreach (GClass3615 gclass2 in this.List_0)
		{
			if (gclass2.MainCondition != null)
			{
				if (gclass2.IsSplitter)
				{
					if (!gclass2.MainCondition.SubGroups.IsNullOrEmpty<GClass3605>())
					{
						throw new Exception(string.Format("[Dialog {0}] Splitter contains conditions ({1})", this.Id, gclass2.ID));
					}
					if (gclass2.Random != null)
					{
						throw new Exception(string.Format("[Dialog {0}] Splitter has random weight ({1})", this.Id, gclass2.ID));
					}
				}
				else if (gclass2.MainCondition.CompareMethod != ELogicalCompareMethod.Or)
				{
					throw new Exception(string.Format("[Dialog {0}] Main condition comparator is not {1} ({2})", this.Id, "Or", gclass2.ID));
				}
			}
		}
		foreach (GClass3615 gclass3 in this.List_0)
		{
			gclass3.Init(this.List_1);
			this.Dictionary_1[gclass3.ID] = new List<MongoID>();
		}
		foreach (GClass3615 gclass4 in this.List_0)
		{
			bool isSplitter = gclass4.IsSplitter;
			foreach (MongoID mongoID in gclass4.Children)
			{
				if (isSplitter == this.Dictionary_0[mongoID].IsSplitter)
				{
					throw new Exception(string.Format("[Dialog {0}] Nodes of the same type connected directly ({1} to {2})", this.Id, gclass4.ID, mongoID));
				}
				this.Dictionary_1[mongoID].Add(gclass4.ID);
			}
		}
	}

	// Token: 0x0600DA4C RID: 55884 RVA: 0x005805D4 File Offset: 0x0057E7D4
	public void method_1()
	{
		int num = 0;
		Dictionary<MongoID, GClass3647.GClass3650> dictionary = new Dictionary<MongoID, GClass3647.GClass3650>();
		Dictionary<MongoID, GClass3662> dictionary2 = new Dictionary<MongoID, GClass3662>();
		Dictionary<MongoID, IReadOnlyList<GClass3629>> dictionary3 = new Dictionary<MongoID, IReadOnlyList<GClass3629>>();
		Dictionary<MongoID, int> dictionary4 = new Dictionary<MongoID, int>();
		foreach (GClass3615 gclass in this.List_0)
		{
			if (gclass.IsSplitter)
			{
				int num2 = num++;
				dictionary4[gclass.ID] = num2;
				foreach (MongoID mongoID in this.Dictionary_1[gclass.ID])
				{
					if (!gclass.Actions.IsNullOrEmpty<GClass3629>())
					{
						dictionary3[mongoID] = gclass.Actions;
					}
					this.method_4(dictionary, mongoID, num2, gclass.CheckpointType);
				}
				GClass3662 value = new GClass3662(this.Id, num2, ECompareMethod.Equal);
				using (IEnumerator<MongoID> enumerator3 = gclass.Children.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						MongoID mongoID2 = enumerator3.Current;
						if (dictionary2.ContainsKey(mongoID2))
						{
							throw new Exception(string.Format("[Dialog {0}] Node {1} already has the same variable assigned", this.Id, mongoID2));
						}
						dictionary2[mongoID2] = value;
					}
					continue;
				}
			}
			if (gclass.Children.IsNullOrEmpty<MongoID>())
			{
				int variableValue = num++;
				this.method_4(dictionary, gclass.ID, variableValue, GClass3666.ESaveStateType.Dialog);
			}
		}
		Dictionary<MongoID, GClass3664> dictionary5 = new Dictionary<MongoID, GClass3664>();
		foreach (GClass3615 gclass2 in this.List_2)
		{
			uint num3 = 0U;
			foreach (MongoID mongoID3 in gclass2.Children)
			{
				uint? random = this.Dictionary_0[mongoID3].Random;
				if (random != null)
				{
					if (random.Value == 0U)
					{
						throw new Exception(string.Format("Random weight is zero ({0})", mongoID3));
					}
					num3 += random.Value;
				}
			}
			uint num4 = 0U;
			foreach (MongoID key in gclass2.Children)
			{
				uint? random2 = this.Dictionary_0[key].Random;
				if (random2 != null)
				{
					uint num5 = num4 + random2.Value - 1U;
					GClass3664 value2 = new GClass3664(gclass2.ID, num4, num5, num3);
					num4 = num5 + 1U;
					dictionary5[key] = value2;
				}
			}
		}
		Dictionary<MongoID, GClass3666> dictionary6 = new Dictionary<MongoID, GClass3666>();
		foreach (GClass3615 gclass3 in this.List_3)
		{
			List<GClass3629> list = gclass3.Actions.ToList<GClass3629>();
			IReadOnlyList<GClass3629> collection;
			if (dictionary3.TryGetValue(gclass3.ID, out collection))
			{
				list.AddRange(collection);
			}
			GClass3647.GClass3650 variable;
			if (dictionary.TryGetValue(gclass3.ID, out variable))
			{
				list.Add(new GClass3647(variable));
			}
			List<GClass3651> list2 = new List<GClass3651>();
			GClass3662 item;
			if (dictionary2.TryGetValue(gclass3.ID, out item))
			{
				list2.Add(item);
			}
			foreach (GClass3638 gclass4 in list.OfType<GClass3638>())
			{
				GClass3655 item2 = new GClass3655(gclass4.QuestId, gclass4.ConditionId, gclass4.PartialHandover);
				list2.Add(item2);
			}
			List<GClass3654> list3 = new List<GClass3654>();
			foreach (GClass3605 gclass5 in gclass3.MainCondition.SubGroups)
			{
				if (gclass5.CompareMethod != ELogicalCompareMethod.And)
				{
					throw new Exception(string.Format("[Dialog {0}] SubCondition comparator is not {1} ({2})", this.Id, "Or", gclass3.ID));
				}
				List<GClass3651> list4 = new List<GClass3651>(list2);
				foreach (GClass3606 gclass6 in gclass5.Conditions)
				{
					GClass3651 item3 = gclass6.ToDialogCondition();
					list4.Add(item3);
				}
				GClass3654 item4 = new GClass3654(list4);
				list3.Add(item4);
			}
			if (list3.Count == 0 && list2.Any<GClass3651>())
			{
				GClass3654 item5 = new GClass3654(list2);
				list3.Add(item5);
			}
			GClass3664 random3;
			dictionary5.TryGetValue(gclass3.ID, out random3);
			GClass3653 trigger = new GClass3653(list3, random3);
			GClass3666 value3 = new GClass3666(gclass3, trigger, list);
			dictionary6[gclass3.ID] = value3;
		}
		MongoID[] subTraders = this.method_2();
		Dictionary<string, Dictionary<string, string>> localizationDictionary = this.method_3();
		this.DialogTemplate = new GClass3665(this.Id, this.TraderID, subTraders, dictionary6.Values.ToList<GClass3666>(), localizationDictionary, dictionary4);
	}

	// Token: 0x0600DA4D RID: 55885 RVA: 0x00580BF8 File Offset: 0x0057EDF8
	public MongoID[] method_2()
	{
		List<MongoID> list = new List<MongoID>();
		foreach (GClass3615 gclass in this.List_0)
		{
			if (!gclass.IsSplitter)
			{
				foreach (GClass3612 gclass2 in gclass.MainCondition.GetConditions<GClass3612>())
				{
					if (!(gclass2.TraderId == this.TraderID) && !list.Contains(gclass2.TraderId))
					{
						list.Add(gclass2.TraderId);
					}
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x0600DA4E RID: 55886 RVA: 0x00580CC8 File Offset: 0x0057EEC8
	public Dictionary<string, Dictionary<string, string>> method_3()
	{
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		foreach (GClass3615 gclass in this.List_0)
		{
			if (!gclass.IsSplitter)
			{
				GClass3616 playback = gclass.Playback;
				if (playback == null || !playback.subtitleKeysWithParams.IsNullOrEmpty<GClass4074>())
				{
					foreach (GClass4074 gclass2 in gclass.Playback.subtitleKeysWithParams)
					{
						if (((gclass2 != null) ? gclass2.Locale : null) != null && !string.IsNullOrEmpty(gclass2.Key))
						{
							foreach (KeyValuePair<string, string> keyValuePair in gclass2.Locale)
							{
								string text;
								string text2;
								keyValuePair.Deconstruct(out text, out text2);
								string key = text;
								string value = text2;
								if (!string.IsNullOrEmpty(value))
								{
									if (!dictionary.ContainsKey(key))
									{
										dictionary[key] = new Dictionary<string, string>();
									}
									dictionary[key][gclass2.Key] = value;
								}
							}
						}
					}
				}
			}
		}
		return dictionary;
	}

	// Token: 0x0600DA4F RID: 55887 RVA: 0x00580E60 File Offset: 0x0057F060
	public void method_4(in Dictionary<MongoID, GClass3647.GClass3650> saveVariablesContainer, MongoID nodeId, int variableValue, GClass3666.ESaveStateType saveType)
	{
		GClass3615 gclass = this.Dictionary_0[nodeId];
		if (gclass.IsSplitter)
		{
			throw new Exception(string.Format("[Dialog {0}] Splitter cannot have save variables {1}", this.Id, nodeId));
		}
		if (saveVariablesContainer.ContainsKey(nodeId))
		{
			throw new Exception(string.Format("[Dialog {0}] Line {1} already has a main SaveVariable", this.Id, nodeId));
		}
		if (gclass.CheckpointType > saveType)
		{
			saveType = gclass.CheckpointType;
		}
		GClass3647.GClass3650 value = new GClass3647.GClass3650(this.Id, variableValue, saveType);
		saveVariablesContainer[nodeId] = value;
	}

	// Token: 0x0400A714 RID: 42772
	[JsonProperty("id")]
	public readonly MongoID Id;

	// Token: 0x0400A715 RID: 42773
	[JsonProperty("traderId")]
	public readonly MongoID TraderID;

	// Token: 0x0400A716 RID: 42774
	[JsonProperty("name")]
	public readonly string Name;

	// Token: 0x0400A717 RID: 42775
	[JsonProperty("nodes")]
	public List<GClass3615> List_0;

	// Token: 0x0400A718 RID: 42776
	[JsonProperty("connections")]
	public List<GClass3600> List_1;

	// Token: 0x0400A719 RID: 42777
	[NonSerialized]
	public Dictionary<MongoID, GClass3615> Dictionary_0 = new Dictionary<MongoID, GClass3615>();

	// Token: 0x0400A71A RID: 42778
	[NonSerialized]
	public List<GClass3615> List_2 = new List<GClass3615>();

	// Token: 0x0400A71B RID: 42779
	[NonSerialized]
	public List<GClass3615> List_3 = new List<GClass3615>();

	// Token: 0x0400A71C RID: 42780
	[NonSerialized]
	public Dictionary<MongoID, List<MongoID>> Dictionary_1 = new Dictionary<MongoID, List<MongoID>>();

	// Token: 0x0400A71D RID: 42781
	[CompilerGenerated]
	[NonSerialized]
	public GClass3665 Gclass3665_0;
}
