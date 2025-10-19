using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200147F RID: 5247
	public class ShrinkingCircleQTE : QTEAction
	{
		// Token: 0x0600A810 RID: 43024 RVA: 0x004F8680 File Offset: 0x004F6880
		public override Task<bool> StartAction(QuickTimeEvent quickTimeEvent)
		{
			ShrinkingCircleQTE.Struct703 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.shrinkingCircleQTE_0 = this;
			@struct.quickTimeEvent = quickTimeEvent;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ShrinkingCircleQTE.Struct703>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A811 RID: 43025 RVA: 0x004F86CC File Offset: 0x004F68CC
		public Task<bool> method_0()
		{
			ShrinkingCircleQTE.Struct702 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.shrinkingCircleQTE_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ShrinkingCircleQTE.Struct702>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A812 RID: 43026 RVA: 0x004F8710 File Offset: 0x004F6910
		public bool method_1()
		{
			float x = this._dynamicCircleOuterBorder.transform.localScale.x;
			bool flag = (double)x >= this.double_1 && (double)x <= this.double_0;
			return Input.GetKeyDown(this._targetInput) && flag;
		}

		// Token: 0x0600A813 RID: 43027 RVA: 0x004F875C File Offset: 0x004F695C
		public void method_2(bool success)
		{
			if (success)
			{
				this._staticCircleImage.sprite = this._spriteGood;
				this._staticBackgroundImage.sprite = this._staticBackgroundSpriteGood;
				this._dynamicCircleImage.sprite = this._spriteGood;
				return;
			}
			this._staticCircleImage.sprite = this._spriteBad;
			this._staticBackgroundImage.sprite = this._staticBackgroundSpriteBad;
			this._dynamicCircleImage.sprite = this._spriteBad;
		}

		// Token: 0x0600A814 RID: 43028 RVA: 0x004F87D4 File Offset: 0x004F69D4
		public Task method_3(bool success)
		{
			ShrinkingCircleQTE.Struct701 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.shrinkingCircleQTE_0 = this;
			@struct.success = success;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ShrinkingCircleQTE.Struct701>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x040087EA RID: 34794
		private const float float_0 = 3f;

		// Token: 0x040087EB RID: 34795
		[SerializeField]
		private float _speed = 1f;

		// Token: 0x040087EC RID: 34796
		[SerializeField]
		private Vector2 _successRange = new Vector2(0.3f, 0.05f);

		// Token: 0x040087ED RID: 34797
		[SerializeField]
		private float _minScale = 0.25f;

		// Token: 0x040087EE RID: 34798
		[SerializeField]
		private KeyCode _targetInput;

		// Token: 0x040087EF RID: 34799
		[Space(10f)]
		[SerializeField]
		private Image _dynamicCircleImage;

		// Token: 0x040087F0 RID: 34800
		[SerializeField]
		private Transform _dynamicCircleInnerBorder;

		// Token: 0x040087F1 RID: 34801
		[SerializeField]
		private Transform _dynamicCircleOuterBorder;

		// Token: 0x040087F2 RID: 34802
		[Space(10f)]
		[SerializeField]
		private Image _staticCircleImage;

		// Token: 0x040087F3 RID: 34803
		[SerializeField]
		private Transform _staticCircleInnerBorder;

		// Token: 0x040087F4 RID: 34804
		[SerializeField]
		private Transform _staticCircleOuterBorder;

		// Token: 0x040087F5 RID: 34805
		[Space(10f)]
		[SerializeField]
		private Image _staticBackgroundImage;

		// Token: 0x040087F6 RID: 34806
		[SerializeField]
		private Sprite _staticBackgroundSpriteBad;

		// Token: 0x040087F7 RID: 34807
		[SerializeField]
		private Sprite _staticBackgroundSpriteGood;

		// Token: 0x040087F8 RID: 34808
		[Space(10f)]
		[SerializeField]
		private Sprite _spriteBad;

		// Token: 0x040087F9 RID: 34809
		[SerializeField]
		private Sprite _spriteGood;

		// Token: 0x040087FA RID: 34810
		private double double_0;

		// Token: 0x040087FB RID: 34811
		private double double_1;

		// Token: 0x040087FC RID: 34812
		private bool bool_0;

		// Token: 0x040087FD RID: 34813
		private int int_0;
	}
}
