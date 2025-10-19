using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001EA5 RID: 7845
public class GClass3794
{
	// Token: 0x140003F1 RID: 1009
	// (add) Token: 0x0600F1D7 RID: 61911 RVA: 0x005D8BE0 File Offset: 0x005D6DE0
	// (remove) Token: 0x0600F1D8 RID: 61912 RVA: 0x005D8C18 File Offset: 0x005D6E18
	public event Action OnFavoriteQuestAddedOrRemoved
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600F1D9 RID: 61913 RVA: 0x005D8C50 File Offset: 0x005D6E50
	public GClass3794(AbstractQuestControllerClass questController)
	{
		string stringForProfile = PlayerPrefHelperClass.GetStringForProfile("favorite_quests", "[]");
		try
		{
			this.HashSet_0 = JsonConvert.DeserializeObject<HashSet<string>>(stringForProfile);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Prefs Deserialize Error: {0}", arg));
			this.HashSet_0 = new HashSet<string>();
			PlayerPrefHelperClass.SetString("favorite_quests", "[]");
		}
		this.AbstractQuestControllerClass = questController;
	}

	// Token: 0x0600F1DA RID: 61914 RVA: 0x005D8CC8 File Offset: 0x005D6EC8
	public void ToggleFavorite(string questId)
	{
		if (!this.HashSet_0.Remove(questId))
		{
			this.HashSet_0.Add(questId);
		}
		string value = JsonConvert.SerializeObject(this.HashSet_0);
		PlayerPrefHelperClass.SetStringForProfile("favorite_quests", value);
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600F1DB RID: 61915 RVA: 0x005D8D18 File Offset: 0x005D6F18
	public bool IsFavorite(string questId)
	{
		GClass3794.Class3023 @class = new GClass3794.Class3023();
		@class.questId = questId;
		QuestClass questClass = this.AbstractQuestControllerClass.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
		bool flag = questClass != null && questClass.QuestStatus != EQuestStatus.Fail && questClass.QuestStatus != EQuestStatus.Success;
		return this.HashSet_0.Contains(@class.questId) && flag;
	}

	// Token: 0x0400B877 RID: 47223
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400B878 RID: 47224
	[NonSerialized]
	public HashSet<string> HashSet_0;

	// Token: 0x0400B879 RID: 47225
	[NonSerialized]
	public AbstractQuestControllerClass AbstractQuestControllerClass;

	// Token: 0x02003595 RID: 13717
	[CompilerGenerated]
	public class Class3023
	{
		// Token: 0x06014F18 RID: 85784 RVA: 0x0025B607 File Offset: 0x00259807
		public bool method_0(QuestClass x)
		{
			return x.Id == this.questId;
		}

		// Token: 0x04011A5C RID: 72284
		public string questId;
	}
}
