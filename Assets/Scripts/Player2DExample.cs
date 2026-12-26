// dnSpy decompiler from Assembly-CSharp.dll class: Player2DExample
using System;
using UnityEngine;

public class Player2DExample : MonoBehaviour
{
	private void Update()
	{
		Vector3 vector = Vector3.right * this.joystick.Horizontal + Vector3.up * this.joystick.Vertical;
		if (vector != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(Vector3.forward, vector);
			base.transform.Translate(vector * this.moveSpeed * Time.deltaTime, Space.World);
		}
	}

	public float moveSpeed = 8f;

	public Joystick joystick;
}
