using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF2 RID: 7154
	public class HandlerPlaySound : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8EB RID: 55531 RVA: 0x00207B55 File Offset: 0x00205D55
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._playTriggerId, new Action<TriggerEvent>(this.method_2));
			GClass3592.Instance.Subscribe(this._stopTriggerId, new Action<TriggerEvent>(this.method_3));
		}

		// Token: 0x0600D8EC RID: 55532 RVA: 0x0057C420 File Offset: 0x0057A620
		public void method_0()
		{
			Vector3 position = base.transform.position;
			if (this._overrideSoundPosition != null)
			{
				position = this._overrideSoundPosition.position;
			}
			float distance = CameraClass.Instance.Distance(position);
			this.betterSource_0 = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, this._audioClip, distance, BetterAudio.AudioSourceGroupType.InteractiveObjects, 15, 1f, EOcclusionTest.None, null, false);
			if (this.betterSource_0 == null)
			{
				return;
			}
			this.betterSource_0.SetBaseVolume(this._volume);
		}

		// Token: 0x0600D8ED RID: 55533 RVA: 0x00207B8F File Offset: 0x00205D8F
		public void method_1()
		{
			if (this.betterSource_0 == null)
			{
				return;
			}
			this.betterSource_0.Release();
		}

		// Token: 0x17002532 RID: 9522
		// (get) Token: 0x0600D8EE RID: 55534 RVA: 0x00207BAB File Offset: 0x00205DAB
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._playTriggerId;
				yield return this._stopTriggerId;
				yield break;
			}
		}

		// Token: 0x0600D8EF RID: 55535 RVA: 0x0057C4A4 File Offset: 0x0057A6A4
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (this._playTriggerId.Equals(oldId))
			{
				this._playTriggerId = newId;
				return true;
			}
			if (this._stopTriggerId.Equals(oldId))
			{
				this._stopTriggerId = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17002533 RID: 9523
		// (get) Token: 0x0600D8F0 RID: 55536 RVA: 0x00207BBB File Offset: 0x00205DBB
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002534 RID: 9524
		// (get) Token: 0x0600D8F1 RID: 55537 RVA: 0x00207BC4 File Offset: 0x00205DC4
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002535 RID: 9525
		// (get) Token: 0x0600D8F2 RID: 55538 RVA: 0x00207BCC File Offset: 0x00205DCC
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D8F4 RID: 55540 RVA: 0x00207BE2 File Offset: 0x00205DE2
		[CompilerGenerated]
		public void method_2(TriggerEvent _)
		{
			this.method_0();
		}

		// Token: 0x0600D8F5 RID: 55541 RVA: 0x00207BEA File Offset: 0x00205DEA
		[CompilerGenerated]
		public void method_3(TriggerEvent _)
		{
			this.method_1();
		}

		// Token: 0x0400A634 RID: 42548
		[SerializeField]
		private string _playTriggerId;

		// Token: 0x0400A635 RID: 42549
		[SerializeField]
		private string _stopTriggerId;

		// Token: 0x0400A636 RID: 42550
		[SerializeField]
		private AudioClip _audioClip;

		// Token: 0x0400A637 RID: 42551
		[SerializeField]
		[Range(0f, 1f)]
		private float _volume = 1f;

		// Token: 0x0400A638 RID: 42552
		[SerializeField]
		private Transform _overrideSoundPosition;

		// Token: 0x0400A639 RID: 42553
		private BetterSource betterSource_0;
	}
}
