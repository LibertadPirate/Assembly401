using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D80 RID: 7552
	[RequireComponent(typeof(BattleUIComponentAnimation))]
	public class BattleStancePanel : UIElement
	{
		// Token: 0x0600E750 RID: 59216 RVA: 0x005AFC7C File Offset: 0x005ADE7C
		public void Awake()
		{
			this.method_2(1f, 1);
			this.method_5(1f, 1f, 1);
			this.SetNoiseLevel(0);
			this.int_0 = 0;
			for (int i = 0; i < 20; i++)
			{
				BattleStanceNotch battleStanceNotch = UnityEngine.Object.Instantiate<BattleStanceNotch>(this._battleStanceNotchTemplate);
				battleStanceNotch.Init(this._notchesPlaceholder);
				this.dictionary_0.Add(battleStanceNotch, 0.05f * (float)i);
			}
			this.dictionary_0.Add(this._finalNotch, 1f);
		}

		// Token: 0x0600E751 RID: 59217 RVA: 0x0021213E File Offset: 0x0021033E
		public void SetNoiseLevel(int index)
		{
			this._noiseLevel.SetNoiseLevel(index);
		}

		// Token: 0x0600E752 RID: 59218 RVA: 0x005AFD04 File Offset: 0x005ADF04
		public void Update()
		{
			if (this.player_0 == null)
			{
				return;
			}
			this._sprintFillImage.fillAmount = this.player_0.Physical.Stamina.NormalValue;
			this._handsFillImage.fillAmount = this.player_0.Physical.HandsStamina.NormalValue;
			this._sprintFillImage.sprite = ((this.player_0.Physical.Stamina.Current < 15f) ? this._exhaustedFillSprite : this._defaultFillSprite);
			this._handsFillImage.sprite = ((this.player_0.Physical.HandsStamina.Current < 15f) ? this._exhaustedFillSprite : this._defaultFillSpriteForHands);
		}

		// Token: 0x0600E753 RID: 59219 RVA: 0x005AFDC4 File Offset: 0x005ADFC4
		public void Show(Player player)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this.player_0 = player;
			this._voipPanel.Show(this.player_0.VoipController);
			this._bipodPanel.Show(this.player_0);
			this.method_0();
			this.method_2(this.player_0.IsInPronePose ? -0.35f : this.player_0.PoseLevel, this.player_0.MovementContext.CovertNoiseLevel);
			this.player_0.MovementContext.OnSmoothedPoseLevelChange += this.method_2;
			this.player_0.OnSpeedChangedEvent += this.method_5;
			this.player_0.MovementContext.OnMaxSpeedChangedEvent += this.method_6;
			this.player_0.Physical.OnSprintStateChangedEvent += this.method_1;
			this.method_6(player.MovementContext.StateSpeedLimit, player.MovementContext.ClampedSpeed, player.MovementContext.MaxSpeed, 1);
			this.SetNoiseLevel(this.player_0.MovementContext.CovertNoiseLevel);
			this.battleUIComponentAnimation_0.Close();
		}

		// Token: 0x0600E754 RID: 59220 RVA: 0x0021214C File Offset: 0x0021034C
		public void AnimatedShow(bool autohide)
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Show(autohide, 0f).HandleExceptions();
			}
		}

		// Token: 0x0600E755 RID: 59221 RVA: 0x00212172 File Offset: 0x00210372
		public void AnimatedHide(float delaySeconds = 0f)
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(delaySeconds).HandleExceptions();
			}
		}

		// Token: 0x0600E756 RID: 59222 RVA: 0x005AFF20 File Offset: 0x005AE120
		public void method_0()
		{
			if (this.player_0 == null)
			{
				return;
			}
			this.player_0.MovementContext.OnSmoothedPoseLevelChange -= this.method_2;
			this.player_0.OnSpeedChangedEvent -= this.method_5;
			this.player_0.MovementContext.OnMaxSpeedChangedEvent -= this.method_6;
			this.player_0.Physical.OnSprintStateChangedEvent -= this.method_1;
		}

		// Token: 0x0600E757 RID: 59223 RVA: 0x00212193 File Offset: 0x00210393
		public void method_1(bool b)
		{
			this.SetNoiseLevel(this.player_0.MovementContext.CovertNoiseLevel);
		}

		// Token: 0x0600E758 RID: 59224 RVA: 0x005AFFA8 File Offset: 0x005AE1A8
		public void method_2(float type, int noise)
		{
			if (Math.Abs(this.float_0 - type) < Mathf.Epsilon)
			{
				return;
			}
			this.SetNoiseLevel(noise);
			this.float_0 = type;
			foreach (BattleStance battleStance in this._battleStances)
			{
				battleStance.StanceObject.SetActive(false);
			}
			float num = BattleStancePanel.smethod_0(this._battleStances.Select(new Func<BattleStance, float>(BattleStancePanel.Class2759.class2759_0.method_0)), type);
			for (int i = 0; i < this._battleStances.Count; i++)
			{
				if (Math.Abs(this._battleStances[i].PoseFactor - num).IsZero())
				{
					this.method_4();
					this.method_3(this.int_0, i, this.int_0 < i);
					this._stanceSlider.value = num;
					return;
				}
			}
			Debug.LogError(string.Format("Stance on {0} is null! Ask Pauld for help", type));
		}

		// Token: 0x0600E759 RID: 59225 RVA: 0x005B00C8 File Offset: 0x005AE2C8
		public void method_3(int current, int to, bool direction)
		{
			BattleStancePanel.Class2760 @class = new BattleStancePanel.Class2760();
			@class.battleStancePanel_0 = this;
			@class.current = current;
			@class.to = to;
			@class.direction = direction;
			if (@class.current == @class.to)
			{
				foreach (BattleStance battleStance in this._battleStances)
				{
					battleStance.StanceObject.SetActive(false);
				}
				this.method_4();
				this._battleStances.ElementAt(@class.current).StanceObject.SetActive(true);
				this.int_0 = @class.to;
				return;
			}
			this._battleStances.ElementAt(@class.current).StanceObject.SetActive(false);
			@class.current += (@class.direction ? 1 : -1);
			this._battleStances.ElementAt(@class.current).StanceObject.SetActive(true);
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			this.coroutine_0 = this.WaitFrames(2, new Action(@class.method_0));
		}

		// Token: 0x0600E75A RID: 59226 RVA: 0x002121AB File Offset: 0x002103AB
		public void method_4()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
		}

		// Token: 0x0600E75B RID: 59227 RVA: 0x002121C1 File Offset: 0x002103C1
		public void method_5(float inputSpeed, float maxCharacterSpeed = 1f, int noise = 1)
		{
			this._speedSlider.maxValue = maxCharacterSpeed;
			this._speedSlider.value = inputSpeed;
			this.SetNoiseLevel(noise);
		}

		// Token: 0x0600E75C RID: 59228 RVA: 0x005B01F8 File Offset: 0x005AE3F8
		public void method_6(float stateSpeedLimit, float clampedSpeed, float maxSpeed = 1f, int noise = 1)
		{
			foreach (KeyValuePair<BattleStanceNotch, float> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Key.Show(Math.Round((double)(keyValuePair.Value - stateSpeedLimit / maxSpeed), 2) <= (double)Mathf.Epsilon);
			}
			this.method_5(clampedSpeed, maxSpeed, noise);
		}

		// Token: 0x0600E75D RID: 59229 RVA: 0x005B0278 File Offset: 0x005AE478
		public static float smethod_0(IEnumerable<float> values, float value)
		{
			BattleStancePanel.Class2761 @class = new BattleStancePanel.Class2761();
			@class.value = value;
			return values.OrderBy(new Func<float, float>(@class.method_0)).FirstOrDefault<float>();
		}

		// Token: 0x0600E75E RID: 59230 RVA: 0x005B02AC File Offset: 0x005AE4AC
		public override void Close()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.StopAnimation();
			}
			this._voipPanel.Close();
			this._bipodPanel.Close();
			this.method_4();
			this.method_0();
			base.Close();
		}

		// Token: 0x0400AF20 RID: 44832
		[SerializeField]
		private List<BattleStance> _battleStances;

		// Token: 0x0400AF21 RID: 44833
		[SerializeField]
		private BattleUINoiseLevel _noiseLevel;

		// Token: 0x0400AF22 RID: 44834
		[SerializeField]
		private BattleStanceNotch _battleStanceNotchTemplate;

		// Token: 0x0400AF23 RID: 44835
		[SerializeField]
		private BattleUiVoipPanel _voipPanel;

		// Token: 0x0400AF24 RID: 44836
		[SerializeField]
		private BattleStanceNotch _finalNotch;

		// Token: 0x0400AF25 RID: 44837
		[SerializeField]
		private BattleUiBipodPanel _bipodPanel;

		// Token: 0x0400AF26 RID: 44838
		[SerializeField]
		private RectTransform _notchesPlaceholder;

		// Token: 0x0400AF27 RID: 44839
		[SerializeField]
		private Slider _stanceSlider;

		// Token: 0x0400AF28 RID: 44840
		[SerializeField]
		private Slider _speedSlider;

		// Token: 0x0400AF29 RID: 44841
		[SerializeField]
		private Image _sprintFillImage;

		// Token: 0x0400AF2A RID: 44842
		[SerializeField]
		private Image _handsFillImage;

		// Token: 0x0400AF2B RID: 44843
		[SerializeField]
		private Sprite _defaultFillSprite;

		// Token: 0x0400AF2C RID: 44844
		[SerializeField]
		private Sprite _defaultFillSpriteForHands;

		// Token: 0x0400AF2D RID: 44845
		[SerializeField]
		private Sprite _exhaustedFillSprite;

		// Token: 0x0400AF2E RID: 44846
		private BattleUIComponentAnimation battleUIComponentAnimation_0;

		// Token: 0x0400AF2F RID: 44847
		private Player player_0;

		// Token: 0x0400AF30 RID: 44848
		private int int_0;

		// Token: 0x0400AF31 RID: 44849
		private Coroutine coroutine_0;

		// Token: 0x0400AF32 RID: 44850
		private float float_0;

		// Token: 0x0400AF33 RID: 44851
		private readonly Dictionary<BattleStanceNotch, float> dictionary_0 = new Dictionary<BattleStanceNotch, float>();

		// Token: 0x020033CB RID: 13259
		[CompilerGenerated]
		[Serializable]
		public class Class2759
		{
			// Token: 0x0601496F RID: 84335 RVA: 0x002578BF File Offset: 0x00255ABF
			public float method_0(BattleStance x)
			{
				return x.PoseFactor;
			}

			// Token: 0x04011419 RID: 70681
			public static readonly BattleStancePanel.Class2759 class2759_0 = new BattleStancePanel.Class2759();

			// Token: 0x0401141A RID: 70682
			public static Func<BattleStance, float> func_0;
		}

		// Token: 0x020033CC RID: 13260
		[CompilerGenerated]
		public class Class2760
		{
			// Token: 0x06014971 RID: 84337 RVA: 0x002578CF File Offset: 0x00255ACF
			public void method_0()
			{
				this.battleStancePanel_0.method_3(this.current, this.to, this.direction);
			}

			// Token: 0x0401141B RID: 70683
			public BattleStancePanel battleStancePanel_0;

			// Token: 0x0401141C RID: 70684
			public int current;

			// Token: 0x0401141D RID: 70685
			public int to;

			// Token: 0x0401141E RID: 70686
			public bool direction;
		}

		// Token: 0x020033CD RID: 13261
		[CompilerGenerated]
		public class Class2761
		{
			// Token: 0x06014973 RID: 84339 RVA: 0x002578F6 File Offset: 0x00255AF6
			public float method_0(float x)
			{
				return Math.Abs(this.value - x);
			}

			// Token: 0x0401141F RID: 70687
			public float value;
		}
	}
}
