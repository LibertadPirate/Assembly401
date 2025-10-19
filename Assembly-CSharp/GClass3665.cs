using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001C61 RID: 7265
[JsonObject(MemberSerialization.OptIn)]
public class GClass3665
{
	// Token: 0x0600DC1A RID: 56346 RVA: 0x00583658 File Offset: 0x00581858
	public GClass3665(MongoID id, MongoID mainTrader, MongoID[] subTraders, IReadOnlyList<GClass3666> lines, IReadOnlyDictionary<string, Dictionary<string, string>> localizationDictionary, IReadOnlyDictionary<MongoID, int> startPoints = null)
	{
		this.Id = id;
		this.MainVariable = id;
		this.MainTrader = mainTrader;
		this.SubTraders = subTraders;
		this.Lines = lines;
		this.StartPoints = (startPoints ?? new Dictionary<MongoID, int>());
		this.LocalizationDictionary = localizationDictionary;
		this.method_0(localizationDictionary);
	}

	// Token: 0x17002632 RID: 9778
	// (get) Token: 0x0600DC1B RID: 56347 RVA: 0x002099B3 File Offset: 0x00207BB3
	// (set) Token: 0x0600DC1C RID: 56348 RVA: 0x002099BB File Offset: 0x00207BBB
	[JsonProperty("CanBeFirstDialogue")]
	public bool CanBeFirstDialog { get; set; } = true;

	// Token: 0x0600DC1D RID: 56349 RVA: 0x005836B8 File Offset: 0x005818B8
	public void method_0(IReadOnlyDictionary<string, Dictionary<string, string>> localizationDictionary)
	{
		if (LocaleManagerClass.LocaleManagerClass == null)
		{
			Debug.LogError(string.Format("Cannot setup localization for dialog {0}. LocalizationManager is null", this.Id));
			return;
		}
		foreach (KeyValuePair<string, Dictionary<string, string>> keyValuePair in localizationDictionary)
		{
			string text;
			Dictionary<string, string> dictionary;
			keyValuePair.Deconstruct(out text, out dictionary);
			string localeId = text;
			Dictionary<string, string> newLocale = dictionary;
			LocaleManagerClass.LocaleManagerClass.UpdateLocales(localeId, newLocale);
		}
	}

	// Token: 0x0600DC1E RID: 56350 RVA: 0x002099C4 File Offset: 0x00207BC4
	public int GetStartVariableValue(MongoID startPoint)
	{
		return this.StartPoints[startPoint];
	}

	// Token: 0x0600DC1F RID: 56351 RVA: 0x002099D2 File Offset: 0x00207BD2
	public bool HasTraderId(MongoID traderId)
	{
		return this.MainTrader == traderId || this.SubTraders.Contains(traderId);
	}

	// Token: 0x0600DC20 RID: 56352 RVA: 0x0058373C File Offset: 0x0058193C
	public Task DownloadDialogImages(GInterface221 imagesLoader)
	{
		GClass3665.Struct952 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3665_0 = this;
		@struct.imagesLoader = imagesLoader;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3665.Struct952>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400A7B9 RID: 42937
	[JsonProperty("Id")]
	public readonly MongoID Id;

	// Token: 0x0400A7BA RID: 42938
	[JsonProperty("MainVariable")]
	public readonly MongoID MainVariable;

	// Token: 0x0400A7BB RID: 42939
	[JsonProperty("Trader")]
	public readonly MongoID MainTrader;

	// Token: 0x0400A7BC RID: 42940
	[JsonProperty("SubTraders")]
	public readonly MongoID[] SubTraders;

	// Token: 0x0400A7BD RID: 42941
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A7BE RID: 42942
	[JsonProperty("Lines")]
	public readonly IReadOnlyList<GClass3666> Lines;

	// Token: 0x0400A7BF RID: 42943
	[JsonProperty("StartPoints")]
	public readonly IReadOnlyDictionary<MongoID, int> StartPoints;

	// Token: 0x0400A7C0 RID: 42944
	[JsonProperty("localization")]
	public IReadOnlyDictionary<string, Dictionary<string, string>> LocalizationDictionary;
}
