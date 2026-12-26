// dnSpy decompiler from Assembly-CSharp.dll class: Player3DExample
using System;
using UnityEngine;

public class Player3DExample : MonoBehaviour
{
	private void Update()
	{
		Vector3 vector = Vector3.right * this.joystick.Horizontal + Vector3.forward * this.joystick.Vertical;
		if (vector != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(vector);
			base.transform.Translate(vector * this.moveSpeed * Time.deltaTime, Space.World);
		}
	}

	public float moveSpeed = 8f;

	public Joystick joystick;
}
