using System;
using UnityEngine;

// Token: 0x020005A5 RID: 1445
public class AnimatorSync : ISyncAble
{
	// Token: 0x170007F8 RID: 2040
	// (get) Token: 0x06002F67 RID: 12135 RVA: 0x0019615D File Offset: 0x0019435D
	public int Int32_0
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06002F68 RID: 12136 RVA: 0x00196160 File Offset: 0x00194360
	public void Start()
	{
		if (this._animator == null)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06002F69 RID: 12137 RVA: 0x003300A8 File Offset: 0x0032E2A8
	public override void Serialize(GInterface131 writer)
	{
		writer.Write((this._animator.IsInTransition(this.Int32_0) ? this._animator.GetNextAnimatorStateInfo(this.Int32_0) : this._animator.GetCurrentAnimatorStateInfo(this.Int32_0)).fullPathHash);
		this.method_1(writer);
	}

	// Token: 0x06002F6A RID: 12138 RVA: 0x00330104 File Offset: 0x0032E304
	public void method_1(GInterface131 writer)
	{
		byte b = (byte)this._animator.parameters.Length;
		writer.Write(b);
		for (int i = 0; i < (int)b; i++)
		{
			AnimatorControllerParameter animatorControllerParameter = this._animator.parameters[i];
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
			{
				int integer = this._animator.GetInteger(animatorControllerParameter.nameHash);
				writer.Write(integer);
			}
			else if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
			{
				float @float = this._animator.GetFloat(animatorControllerParameter.nameHash);
				writer.Write(@float);
			}
			else if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
			{
				bool @bool = this._animator.GetBool(animatorControllerParameter.nameHash);
				writer.Write(@bool);
			}
		}
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x003301B8 File Offset: 0x0032E3B8
	public override void Deserialize(IDataReader readerStream)
	{
		int stateNameHash = readerStream.ReadInt32();
		this.method_2(readerStream);
		this._animator.Play(stateNameHash, this.Int32_0, 1f);
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x003301EC File Offset: 0x0032E3EC
	public void method_2(IDataReader reader)
	{
		byte b = reader.ReadByte();
		if ((int)b != this._animator.parameters.Length)
		{
			Debug.LogError(string.Format("{0} wrong animator parameters count. Expect:{1} Actual {2}", base.transform.GetFullPath(false), b, this._animator.parameters.Length));
			return;
		}
		for (int i = 0; i < (int)b; i++)
		{
			AnimatorControllerParameter animatorControllerParameter = this._animator.parameters[i];
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
			{
				int value = reader.ReadInt32();
				this._animator.SetInteger(animatorControllerParameter.nameHash, value);
			}
			else if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
			{
				float value2 = reader.ReadFloat();
				this._animator.SetFloat(animatorControllerParameter.nameHash, value2);
			}
			else if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
			{
				bool value3 = reader.ReadBool();
				this._animator.SetBool(animatorControllerParameter.nameHash, value3);
			}
		}
	}

	// Token: 0x04002543 RID: 9539
	[SerializeField]
	private Animator _animator;
}
