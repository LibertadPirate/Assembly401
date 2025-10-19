using System;
using UnityEngine;

// Token: 0x0200055A RID: 1370
[DisallowMultipleComponent]
public abstract class JointSpawner : MonoBehaviour
{
	// Token: 0x06002C79 RID: 11385 RVA: 0x00327270 File Offset: 0x00325470
	public virtual Joint Create()
	{
		if (this._joint == null)
		{
			base.GetComponent<RigidbodySpawner>().Create();
			this._joint = this.CreateComponent();
			if (this.connectedBody != null)
			{
				Rigidbody rigidbody = this.connectedBody.Create();
				this._joint.connectedBody = rigidbody;
			}
			this._joint.anchor = this.anchor;
			this._joint.axis = this.axis;
			this._joint.autoConfigureConnectedAnchor = this.autoConfigureConnectedAnchor;
			this._joint.connectedAnchor = this.connectedAnchor;
			this._joint.enableCollision = this.enableCollision;
			this._joint.enablePreprocessing = this.enablePreprocessing;
		}
		return this._joint;
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x00194415 File Offset: 0x00192615
	public void Remove()
	{
		if (this._joint != null)
		{
			UnityEngine.Object.Destroy(this._joint);
			this._joint = null;
			base.GetComponent<RigidbodySpawner>().Remove();
		}
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x00194442 File Offset: 0x00192642
	public virtual Joint CreateComponent()
	{
		return base.gameObject.AddComponent<Joint>();
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x0019444F File Offset: 0x0019264F
	public JointSpawner()
	{
	}

	// Token: 0x04002391 RID: 9105
	public RigidbodySpawner connectedBody;

	// Token: 0x04002392 RID: 9106
	public Vector3 anchor;

	// Token: 0x04002393 RID: 9107
	public Vector3 axis;

	// Token: 0x04002394 RID: 9108
	public bool autoConfigureConnectedAnchor;

	// Token: 0x04002395 RID: 9109
	public Vector3 connectedAnchor;

	// Token: 0x04002396 RID: 9110
	public bool enableCollision;

	// Token: 0x04002397 RID: 9111
	public bool enablePreprocessing;

	// Token: 0x04002398 RID: 9112
	protected Joint _joint;
}
