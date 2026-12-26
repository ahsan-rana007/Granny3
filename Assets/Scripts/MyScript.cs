// dnSpy decompiler from Assembly-CSharp.dll class: MyScript
using System;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class MyScript : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		RigidbodyFirstPersonController component = base.GetComponent<RigidbodyFirstPersonController>();
		component.RunAxis = this.Joysticks.inputVector;
		component.mouseLook.LookAxis = this.Touch.TouchDist;
	}

	public FixedJoystick Joysticks;

	public FixedTouchField Touch;
}
