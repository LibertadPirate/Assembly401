using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BEA RID: 7146
	public class HandlerDelay : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8AF RID: 55471 RVA: 0x0020780C File Offset: 0x00205A0C
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._inputTrigger, new Action(this.method_0));
		}

		// Token: 0x0600D8B0 RID: 55472 RVA: 0x0020782A File Offset: 0x00205A2A
		public void method_0()
		{
			base.StartCoroutine(this.method_1());
		}

		// Token: 0x0600D8B1 RID: 55473 RVA: 0x00207839 File Offset: 0x00205A39
		public IEnumerator method_1()
		{
			HandlerDelay.Class2572 @class = new HandlerDelay.Class2572(0);
			@class.handlerDelay_0 = this;
			return @class;
		}

		// Token: 0x17002522 RID: 9506
		// (get) Token: 0x0600D8B2 RID: 55474 RVA: 0x00207848 File Offset: 0x00205A48
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._inputTrigger;
				yield return this._outputTrigger;
				yield break;
			}
		}

		// Token: 0x0600D8B3 RID: 55475 RVA: 0x00207858 File Offset: 0x00205A58
		public virtual void OnRename()
		{
		}

		// Token: 0x0600D8B4 RID: 55476 RVA: 0x0057BEC8 File Offset: 0x0057A0C8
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
			if (oldId.Equals(this._inputTrigger))
			{
				this._inputTrigger = newId;
				this.OnRename();
				return true;
			}
			if (oldId.Equals(this._outputTrigger))
			{
				this._outputTrigger = newId;
				this.OnRename();
				return true;
			}
			return false;
		}

		// Token: 0x17002523 RID: 9507
		// (get) Token: 0x0600D8B5 RID: 55477 RVA: 0x0020785A File Offset: 0x00205A5A
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002524 RID: 9508
		// (get) Token: 0x0600D8B6 RID: 55478 RVA: 0x0020785D File Offset: 0x00205A5D
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002525 RID: 9509
		// (get) Token: 0x0600D8B7 RID: 55479 RVA: 0x00207865 File Offset: 0x00205A65
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0400A616 RID: 42518
		[SerializeField]
		private float _secondsDelay;

		// Token: 0x0400A617 RID: 42519
		[SerializeField]
		private string _inputTrigger;

		// Token: 0x0400A618 RID: 42520
		[SerializeField]
		private string _outputTrigger;
	}
}
