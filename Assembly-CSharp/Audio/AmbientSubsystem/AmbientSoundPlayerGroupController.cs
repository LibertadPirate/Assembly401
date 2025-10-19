using System;
using System.Collections.Generic;
using Audio.AmbientSubsystem.Data;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B21 RID: 2849
	public class AmbientSoundPlayerGroupController : MonoBehaviour
	{
		// Token: 0x06005A62 RID: 23138 RVA: 0x003EE8E8 File Offset: 0x003ECAE8
		public void Awake()
		{
			this.dictionary_0[EDayTime.Day] = this._dayGroup;
			this.dictionary_0[EDayTime.Night] = this._nightGroup;
			this.action_0 = (Action)Delegate.Combine(this.action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3571>(new Action<GClass3571>(this.method_0)));
		}

		// Token: 0x06005A63 RID: 23139 RVA: 0x003EE948 File Offset: 0x003ECB48
		public void method_0(GClass3571 blendEvent)
		{
			EDayTimeBlendState dayTimeBlendState = blendEvent.DayTimeBlendState;
			this.method_1(EDayTime.Day, dayTimeBlendState);
			this.method_1(EDayTime.Night, dayTimeBlendState);
		}

		// Token: 0x06005A64 RID: 23140 RVA: 0x003EE96C File Offset: 0x003ECB6C
		public void method_1(EDayTime dayTime, EDayTimeBlendState blendState)
		{
			bool flag = this.method_2(dayTime, blendState);
			List<AmbientSoundPlayerGroup> list;
			if (!this.dictionary_0.TryGetValue(dayTime, out list))
			{
				return;
			}
			foreach (AmbientSoundPlayerGroup ambientSoundPlayerGroup in list)
			{
				if (ambientSoundPlayerGroup != null)
				{
					ambientSoundPlayerGroup.gameObject.SetActive(flag);
					if (flag)
					{
						ambientSoundPlayerGroup.Play();
					}
					else
					{
						ambientSoundPlayerGroup.Stop(false);
					}
				}
			}
		}

		// Token: 0x06005A65 RID: 23141 RVA: 0x003EE9F8 File Offset: 0x003ECBF8
		public bool method_2(EDayTime targetDayTime, EDayTimeBlendState blendState)
		{
			switch (blendState)
			{
			case EDayTimeBlendState.None:
				return false;
			case EDayTimeBlendState.DayBlendStart:
				return true;
			case EDayTimeBlendState.DayBlendEnd:
				return targetDayTime == EDayTime.Day;
			case EDayTimeBlendState.NightBlendStart:
				return true;
			case EDayTimeBlendState.NightBlendEnd:
				return targetDayTime == EDayTime.Night;
			default:
				Debug.LogError(string.Format("can't recognised current blend state: {0}", blendState));
				return false;
			}
		}

		// Token: 0x06005A66 RID: 23142 RVA: 0x001B47AE File Offset: 0x001B29AE
		public void OnDestroy()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x04005008 RID: 20488
		[SerializeField]
		private List<AmbientSoundPlayerGroup> _dayGroup;

		// Token: 0x04005009 RID: 20489
		[SerializeField]
		private List<AmbientSoundPlayerGroup> _nightGroup;

		// Token: 0x0400500A RID: 20490
		private readonly Dictionary<EDayTime, List<AmbientSoundPlayerGroup>> dictionary_0 = new Dictionary<EDayTime, List<AmbientSoundPlayerGroup>>(2);

		// Token: 0x0400500B RID: 20491
		private Action action_0;
	}
}
