using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020006FD RID: 1789
[Serializable]
public class KeyCodeAnimatorParameter
{
	// Token: 0x06003AEA RID: 15082 RVA: 0x00358280 File Offset: 0x00356480
	public void ProcessInput(Animator animator)
	{
		if (!this._isSetted)
		{
			this.method_0(animator);
		}
		if (Input.GetKeyUp(this.PositiveKeyCode))
		{
			this.PositiveAction();
			return;
		}
		if (Input.GetKeyUp(this.NegativeKeyCode))
		{
			this.NegativeAction();
		}
	}

	// Token: 0x06003AEB RID: 15083 RVA: 0x003582D0 File Offset: 0x003564D0
	public void method_0(Animator animator)
	{
		AnimatorControllerParameter animatorControllerParameter = animator.parameters.FirstOrDefault(new Func<AnimatorControllerParameter, bool>(this.method_2));
		if (animatorControllerParameter != null && animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
		{
			this.method_1(animator);
		}
	}

	// Token: 0x06003AEC RID: 15084 RVA: 0x00358308 File Offset: 0x00356508
	public void method_1(Animator animator)
	{
		KeyCodeAnimatorParameter.Class502 @class = new KeyCodeAnimatorParameter.Class502();
		@class.animator = animator;
		@class.keyCodeAnimatorParameter_0 = this;
		this.PositiveAction = new Action(@class.method_0);
		this.NegativeAction = new Action(@class.method_1);
		this._isSetted = true;
	}

	// Token: 0x06003AEE RID: 15086 RVA: 0x0019E8B0 File Offset: 0x0019CAB0
	[CompilerGenerated]
	public bool method_2(AnimatorControllerParameter parameter)
	{
		return parameter.name == this.Parameter;
	}

	// Token: 0x04002F89 RID: 12169
	public KeyCode PositiveKeyCode;

	// Token: 0x04002F8A RID: 12170
	public KeyCode NegativeKeyCode;

	// Token: 0x04002F8B RID: 12171
	public string Parameter;

	// Token: 0x04002F8C RID: 12172
	[NonSerialized]
	public Action PositiveAction;

	// Token: 0x04002F8D RID: 12173
	[NonSerialized]
	public Action NegativeAction;

	// Token: 0x04002F8E RID: 12174
	[SerializeField]
	public bool _isSetted;

	// Token: 0x0200245C RID: 9308
	[CompilerGenerated]
	public class Class502
	{
		// Token: 0x060113D9 RID: 70617 RVA: 0x00233399 File Offset: 0x00231599
		public void method_0()
		{
			this.animator.SetBool(this.keyCodeAnimatorParameter_0.Parameter, true);
		}

		// Token: 0x060113DA RID: 70618 RVA: 0x002333B2 File Offset: 0x002315B2
		public void method_1()
		{
			this.animator.SetBool(this.keyCodeAnimatorParameter_0.Parameter, false);
		}

		// Token: 0x0400D76E RID: 55150
		public Animator animator;

		// Token: 0x0400D76F RID: 55151
		public KeyCodeAnimatorParameter keyCodeAnimatorParameter_0;
	}
}
