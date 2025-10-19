using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D85 RID: 7557
	[UsedImplicitly]
	public class BattleUIMalfunctionGlow : UIElement
	{
		// Token: 0x0600E773 RID: 59251 RVA: 0x002122DC File Offset: 0x002104DC
		[UsedImplicitly]
		public void Start()
		{
			this.float_1 = Time.time;
		}

		// Token: 0x0600E774 RID: 59252 RVA: 0x005B07E4 File Offset: 0x005AE9E4
		public bool ShowGlow(BattleUIMalfunctionGlow.EGlowType glowType, bool force = false, float alphaMultiplier = 1f)
		{
			BattleUIMalfunctionGlow.Class2762 @class = new BattleUIMalfunctionGlow.Class2762();
			@class.glowType = glowType;
			this.float_2 = alphaMultiplier;
			if (Time.time - this.float_1 > 2f)
			{
				this.float_1 = Time.time;
				this.int_0 = 0;
			}
			this.int_0++;
			int showGlowAttemptsCount = Singleton<BackendConfigSettingsClass>.Instance.Malfunction.ShowGlowAttemptsCount;
			if (this.int_0 < showGlowAttemptsCount && !force)
			{
				return false;
			}
			this.int_0 = -1000;
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			this.cancellationTokenSource_0 = new CancellationTokenSource();
			BattleUIMalfunctionGlow.GlowParams glowParams = this._glows.First(new Func<BattleUIMalfunctionGlow.GlowParams, bool>(@class.method_0));
			this.method_0(glowParams.Glow, glowParams.Curve, this.cancellationTokenSource_0.Token).HandleExceptions();
			return true;
		}

		// Token: 0x0600E775 RID: 59253 RVA: 0x005B08B8 File Offset: 0x005AEAB8
		public Task method_0(Sprite sprite, AnimationCurve curve, CancellationToken cancellationToken)
		{
			BattleUIMalfunctionGlow.Struct1002 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.battleUIMalfunctionGlow_0 = this;
			@struct.sprite = sprite;
			@struct.curve = curve;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BattleUIMalfunctionGlow.Struct1002>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400AF47 RID: 44871
		private const float float_0 = 2f;

		// Token: 0x0400AF48 RID: 44872
		[SerializeField]
		private Image _glow;

		// Token: 0x0400AF49 RID: 44873
		[SerializeField]
		private BattleUIMalfunctionGlow.GlowParams[] _glows;

		// Token: 0x0400AF4A RID: 44874
		private float float_1;

		// Token: 0x0400AF4B RID: 44875
		private int int_0;

		// Token: 0x0400AF4C RID: 44876
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400AF4D RID: 44877
		private float float_2;

		// Token: 0x020033D0 RID: 13264
		public enum EGlowType
		{
			// Token: 0x04011430 RID: 70704
			Examined,
			// Token: 0x04011431 RID: 70705
			Repaired,
			// Token: 0x04011432 RID: 70706
			TypeExamined
		}

		// Token: 0x020033D1 RID: 13265
		[Serializable]
		public struct GlowParams
		{
			// Token: 0x04011433 RID: 70707
			public BattleUIMalfunctionGlow.EGlowType Type;

			// Token: 0x04011434 RID: 70708
			public Sprite Glow;

			// Token: 0x04011435 RID: 70709
			public AnimationCurve Curve;
		}

		// Token: 0x020033D2 RID: 13266
		[CompilerGenerated]
		public class Class2762
		{
			// Token: 0x06014979 RID: 84345 RVA: 0x00257929 File Offset: 0x00255B29
			public bool method_0(BattleUIMalfunctionGlow.GlowParams t)
			{
				return t.Type == this.glowType;
			}

			// Token: 0x04011436 RID: 70710
			public BattleUIMalfunctionGlow.EGlowType glowType;
		}
	}
}
