// dnSpy decompiler from Assembly-CSharp.dll class: FloatingJoystick
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick
{
	private void Start()
	{
		this.background.gameObject.SetActive(false);
	}

	public override void OnDrag(PointerEventData eventData)
	{
		Vector2 a = eventData.position - this.joystickCenter;
		this.inputVector = ((a.magnitude <= this.background.sizeDelta.x / 2f) ? (a / (this.background.sizeDelta.x / 2f)) : a.normalized);
		base.ClampJoystick();
		this.handle.anchoredPosition = this.inputVector * this.background.sizeDelta.x / 2f * this.handleLimit;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		this.background.gameObject.SetActive(true);
		this.background.position = eventData.position;
		this.handle.anchoredPosition = Vector2.zero;
		this.joystickCenter = eventData.position;
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		this.background.gameObject.SetActive(false);
		this.inputVector = Vector2.zero;
	}

	private Vector2 joystickCenter = Vector2.zero;
}
