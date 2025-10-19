using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DB9 RID: 7609
	public class SpriteAnimationPlayer : UIElement
	{
		// Token: 0x0600E91D RID: 59677 RVA: 0x005B5374 File Offset: 0x005B3574
		public void OnMouseOver()
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			Task task = this.task_0;
			if (task != null && !task.IsCompleted)
			{
				return;
			}
			this.task_0 = this.method_0();
			this.task_0.HandleExceptions();
		}

		// Token: 0x0600E91E RID: 59678 RVA: 0x005B53C0 File Offset: 0x005B35C0
		public void OnMouseExit()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.bool_0 = false;
			Task task = this.task_0;
			if (task != null && !task.IsCompleted)
			{
				return;
			}
			this.task_0 = this.method_0();
			this.task_0.HandleExceptions();
		}

		// Token: 0x0600E91F RID: 59679 RVA: 0x005B540C File Offset: 0x005B360C
		public Task method_0()
		{
			SpriteAnimationPlayer.Struct1015 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.spriteAnimationPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SpriteAnimationPlayer.Struct1015>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B0A9 RID: 45225
		[SerializeField]
		private Image _image;

		// Token: 0x0400B0AA RID: 45226
		[SerializeField]
		private Sprite[] _hoverSprites;

		// Token: 0x0400B0AB RID: 45227
		[SerializeField]
		private float _duration = 0.25f;

		// Token: 0x0400B0AC RID: 45228
		private bool bool_0;

		// Token: 0x0400B0AD RID: 45229
		private int int_0;

		// Token: 0x0400B0AE RID: 45230
		private Task task_0;
	}
}
