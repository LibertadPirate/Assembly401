using System;
using EFT.Interactive;
using UnityEngine;

namespace EFT.BufferZone
{
	// Token: 0x02001C99 RID: 7321
	public class BufferZoneContainer : MonoBehaviour
	{
		// Token: 0x1700269D RID: 9885
		// (get) Token: 0x0600DDD6 RID: 56790 RVA: 0x0020AB29 File Offset: 0x00208D29
		public BufferGates Gates
		{
			get
			{
				return this._gates;
			}
		}

		// Token: 0x1700269E RID: 9886
		// (get) Token: 0x0600DDD7 RID: 56791 RVA: 0x0020AB31 File Offset: 0x00208D31
		public BufferInnerZone InnerZone
		{
			get
			{
				return this._innerZone;
			}
		}

		// Token: 0x1700269F RID: 9887
		// (get) Token: 0x0600DDD8 RID: 56792 RVA: 0x0020AB39 File Offset: 0x00208D39
		public BufferOuterBattleZone BattleOuterZone
		{
			get
			{
				return this._outerBattleZone;
			}
		}

		// Token: 0x170026A0 RID: 9888
		// (get) Token: 0x0600DDD9 RID: 56793 RVA: 0x0020AB41 File Offset: 0x00208D41
		public BufferGateSwitcher InnerSwitcher
		{
			get
			{
				return this._innerSwitcher;
			}
		}

		// Token: 0x170026A1 RID: 9889
		// (get) Token: 0x0600DDDA RID: 56794 RVA: 0x0020AB49 File Offset: 0x00208D49
		public BufferGateSwitcher OuterSwitcher
		{
			get
			{
				return this._outerSwitcher;
			}
		}

		// Token: 0x0600DDDB RID: 56795 RVA: 0x0020AB51 File Offset: 0x00208D51
		public void Awake()
		{
			this._innerZone.SetUpReferences(this);
			this._innerSwitcher.SetUpReferences(this);
			this._outerSwitcher.SetUpReferences(this);
		}

		// Token: 0x0600DDDC RID: 56796 RVA: 0x0020AB77 File Offset: 0x00208D77
		public void Start()
		{
			if (BufferZoneControllerClass.Instance != null)
			{
				this.method_0();
				return;
			}
			BufferZoneControllerClass.OnInitialized += this.method_0;
		}

		// Token: 0x0600DDDD RID: 56797 RVA: 0x0020AB98 File Offset: 0x00208D98
		public void OnDestroy()
		{
			BufferZoneControllerClass.OnInitialized -= this.method_0;
		}

		// Token: 0x0600DDDE RID: 56798 RVA: 0x0020ABAB File Offset: 0x00208DAB
		public void method_0()
		{
			BufferZoneControllerClass.OnInitialized -= this.method_0;
			BufferZoneControllerClass.Instance.RegisterContainer(this);
		}

		// Token: 0x0400A921 RID: 43297
		[SerializeField]
		private BufferGates _gates;

		// Token: 0x0400A922 RID: 43298
		[SerializeField]
		private BufferInnerZone _innerZone;

		// Token: 0x0400A923 RID: 43299
		[SerializeField]
		private BufferOuterBattleZone _outerBattleZone;

		// Token: 0x0400A924 RID: 43300
		[SerializeField]
		private BufferGateSwitcher _innerSwitcher;

		// Token: 0x0400A925 RID: 43301
		[SerializeField]
		private BufferGateSwitcher _outerSwitcher;
	}
}
