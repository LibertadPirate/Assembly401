using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DB8 RID: 7608
	public class PlayerModelView : UIElement
	{
		// Token: 0x17002806 RID: 10246
		// (get) Token: 0x0600E90E RID: 59662 RVA: 0x0021399F File Offset: 0x00211B9F
		public MenuPlayerPoser ModelPlayerPoser
		{
			get
			{
				return this._playerModelLoader.ModelPlayerPoser;
			}
		}

		// Token: 0x17002807 RID: 10247
		// (get) Token: 0x0600E90F RID: 59663 RVA: 0x002139AC File Offset: 0x00211BAC
		public PlayerBody PlayerBody
		{
			get
			{
				return this._playerModelLoader.PlayerBody;
			}
		}

		// Token: 0x17002808 RID: 10248
		// (get) Token: 0x0600E910 RID: 59664 RVA: 0x002139B9 File Offset: 0x00211BB9
		// (set) Token: 0x0600E911 RID: 59665 RVA: 0x002139C1 File Offset: 0x00211BC1
		public bool LoadingComplete { get; set; }

		// Token: 0x140003BE RID: 958
		// (add) Token: 0x0600E912 RID: 59666 RVA: 0x005B515C File Offset: 0x005B335C
		// (remove) Token: 0x0600E913 RID: 59667 RVA: 0x005B5194 File Offset: 0x005B3394
		public event Action LoadingCompletedEvent;

		// Token: 0x0600E914 RID: 59668 RVA: 0x005B51CC File Offset: 0x005B33CC
		public Task Show(Profile profile, InventoryController inventoryController = null, Action onCreated = null, float update = 0f, Vector3? position = null, bool animateWeapon = true)
		{
			PlayerModelView.Struct1013 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerModelView_0 = this;
			@struct.profile = profile;
			@struct.inventoryController = inventoryController;
			@struct.onCreated = onCreated;
			@struct.update = update;
			@struct.position = position;
			@struct.animateWeapon = animateWeapon;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerModelView.Struct1013>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E915 RID: 59669 RVA: 0x005B5244 File Offset: 0x005B3444
		public Task Show(LastPlayerStateClass playerVisual, InventoryController inventoryController = null, Action onCreated = null, float update = 0f, Vector3? position = null, bool animateWeapon = true)
		{
			PlayerModelView.Struct1014 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerModelView_0 = this;
			@struct.playerVisual = playerVisual;
			@struct.inventoryController = inventoryController;
			@struct.onCreated = onCreated;
			@struct.update = update;
			@struct.position = position;
			@struct.animateWeapon = animateWeapon;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerModelView.Struct1014>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E916 RID: 59670 RVA: 0x002139CA File Offset: 0x00211BCA
		public void method_0()
		{
			this._progressSpinner.Close();
			this.LoadingComplete = true;
			Action loadingCompletedEvent = this.LoadingCompletedEvent;
			if (loadingCompletedEvent == null)
			{
				return;
			}
			loadingCompletedEvent();
		}

		// Token: 0x0600E917 RID: 59671 RVA: 0x005B52BC File Offset: 0x005B34BC
		public void Update()
		{
			Vector3 lossyScale = base.transform.lossyScale;
			if ((this._lastLossyScale - lossyScale).sqrMagnitude > 0f)
			{
				this._lastLossyScale = lossyScale;
				base.transform.localScale = base.transform.localScale.Divide(lossyScale);
			}
		}

		// Token: 0x0600E918 RID: 59672 RVA: 0x005B5314 File Offset: 0x005B3514
		public void method_1()
		{
			if (this._loadingCancellation == null)
			{
				return;
			}
			if (!this.LoadingComplete)
			{
				CancellationTokenSource loadingCancellation = this._loadingCancellation;
				if (loadingCancellation != null)
				{
					loadingCancellation.Cancel();
				}
			}
			this._loadingCancellation = null;
			if (this._progressSpinner.gameObject.activeSelf)
			{
				this._progressSpinner.Close();
			}
			this._playerModelLoader.Clear();
		}

		// Token: 0x0600E919 RID: 59673 RVA: 0x002139EE File Offset: 0x00211BEE
		public override void Close()
		{
			this.method_1();
			base.Close();
		}

		// Token: 0x0600E91B RID: 59675 RVA: 0x00213A0F File Offset: 0x00211C0F
		[CompilerGenerated]
		public void method_2()
		{
			if (this._loadingCancellation != null)
			{
				this.method_1();
			}
		}

		// Token: 0x0600E91C RID: 59676 RVA: 0x00213A1F File Offset: 0x00211C1F
		[CompilerGenerated]
		public void method_3()
		{
			this._playerModelLoader.LoadingCompletedEvent -= this.method_0;
		}

		// Token: 0x0400B0A1 RID: 45217
		[SerializeField]
		private ProgressSpinner _progressSpinner;

		// Token: 0x0400B0A2 RID: 45218
		private readonly PlayerModelLoader _playerModelLoader = new PlayerModelLoader();

		// Token: 0x0400B0A3 RID: 45219
		private CancellationTokenSource _loadingCancellation;

		// Token: 0x0400B0A4 RID: 45220
		private Vector3 _position;

		// Token: 0x0400B0A5 RID: 45221
		private bool _animateWeapon;

		// Token: 0x0400B0A6 RID: 45222
		private Vector3 _lastLossyScale;
	}
}
