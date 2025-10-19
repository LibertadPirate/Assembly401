using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using EFT.WeaponMounting;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D82 RID: 7554
	public class BattleUiBipodPanel : UIElement
	{
		// Token: 0x0600E761 RID: 59233 RVA: 0x002121FD File Offset: 0x002103FD
		public void Show(Player player)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.player_0 = player;
			this.method_3();
			this.method_0();
		}

		// Token: 0x0600E762 RID: 59234 RVA: 0x00212223 File Offset: 0x00210423
		public override void Close()
		{
			base.Close();
			this.method_2();
			this.UI.Dispose();
		}

		// Token: 0x0600E763 RID: 59235 RVA: 0x005B02FC File Offset: 0x005AE4FC
		public void method_0()
		{
			this.method_2();
			foreach (MountDirection mountDirection in this._mountDirections)
			{
				mountDirection.DirectionObject.SetActive(false);
			}
			bool isInMountedState = this.player_0.MovementContext.IsInMountedState;
			this._mountImage.SetActive(isInMountedState);
			if (isInMountedState)
			{
				foreach (MountDirection mountDirection2 in this._mountDirections)
				{
					if (mountDirection2.MountSideDirection == this.player_0.MovementContext.PlayerMountingPointData.MountPointData.MountSideDirection)
					{
						mountDirection2.DirectionObject.SetActive(true);
						break;
					}
				}
			}
		}

		// Token: 0x0600E764 RID: 59236 RVA: 0x005B03E8 File Offset: 0x005AE5E8
		public void method_1()
		{
			if (this.sequence_0 != null && this.sequence_0.IsActive())
			{
				return;
			}
			this.sequence_0 = DOTween.Sequence().OnKill(new TweenCallback(this.method_4)).Append(this._mountUnavailableImage.DOFade(1f, this._highlightDuration / 2f)).Append(this._mountUnavailableImage.DOFade(0f, this._highlightDuration / 2f));
		}

		// Token: 0x0600E765 RID: 59237 RVA: 0x0021223C File Offset: 0x0021043C
		public void method_2()
		{
			this.sequence_0.Kill(false);
		}

		// Token: 0x0600E766 RID: 59238 RVA: 0x005B046C File Offset: 0x005AE66C
		public void method_3()
		{
			if (this.player_0 == null)
			{
				return;
			}
			this.player_0.MovementContext.PlayerMountingPointData.OnMountedStateChanged += this.method_0;
			if (this.player_0.WeaponMountingComponent != null)
			{
				IWeaponMountingComponent weaponMountingComponent = this.player_0.WeaponMountingComponent;
				weaponMountingComponent.OnNothingFound = (Action)Delegate.Combine(weaponMountingComponent.OnNothingFound, new Action(this.method_1));
			}
			this.UI.AddDisposable(new Action(this.method_5));
		}

		// Token: 0x0600E768 RID: 59240 RVA: 0x005B04FC File Offset: 0x005AE6FC
		[CompilerGenerated]
		public void method_4()
		{
			Color color = this._mountUnavailableImage.color;
			color.a = 0f;
			this._mountUnavailableImage.color = color;
		}

		// Token: 0x0600E769 RID: 59241 RVA: 0x005B0530 File Offset: 0x005AE730
		[CompilerGenerated]
		public void method_5()
		{
			this.player_0.MovementContext.PlayerMountingPointData.OnMountedStateChanged -= this.method_0;
			if (this.player_0.WeaponMountingComponent != null)
			{
				IWeaponMountingComponent weaponMountingComponent = this.player_0.WeaponMountingComponent;
				weaponMountingComponent.OnNothingFound = (Action)Delegate.Remove(weaponMountingComponent.OnNothingFound, new Action(this.method_1));
			}
		}

		// Token: 0x0400AF36 RID: 44854
		[SerializeField]
		private List<MountDirection> _mountDirections;

		// Token: 0x0400AF37 RID: 44855
		[SerializeField]
		private GameObject _mountImage;

		// Token: 0x0400AF38 RID: 44856
		[SerializeField]
		private Image _mountUnavailableImage;

		// Token: 0x0400AF39 RID: 44857
		[SerializeField]
		private float _highlightDuration = 0.8f;

		// Token: 0x0400AF3A RID: 44858
		private Player player_0;

		// Token: 0x0400AF3B RID: 44859
		private Sequence sequence_0;
	}
}
