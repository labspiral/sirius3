# RTC RS-232 Serial Communication User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](SerialCommUserManual.md) | [한국어](SerialCommUserManual.koKR.md) | [All guides](README.md)

## 1. Configure the RTC port

The RTC5 and RTC6 implementations of `IRtcSerialComm` use the controller’s RS-232 port. RTC4 does not implement this interface. Confirm the connector pinout, voltage levels and peripheral protocol. Framing is fixed at 8 data bits, no parity and one stop bit (8-N-1).

`CtlSerialConfig(baudRate)` defaults to 9,600 baud. The RTC5/6 adapters read and discard pending input during configuration. Set the baud rate before expecting a reply and check the result.

## 2. Choose a transmit method

| Method | Behavior |
|---|---|
| `CtlSerialWrite(byte[])` | Immediate byte output while idle. The adapter rejects writes while busy. |
| `CtlSerialWrite(string)` | Converts the string to UTF-8 before immediate output. |
| `ListSerialWrite(string)` | Records a text command at a position in an RTC list. Check the return value before completing that list. |
| `ListSerialWrite(byte[])` | Converts the bytes to ASCII text in the RTC5/6 adapters. Use an appropriate binary transport if the protocol requires arbitrary bytes. |

A list command schedules transmission. Wire time still depends on baud rate, framing and message length. `OnSerialSent` can fire while a command is being queued. Use a protocol reply or another verified acknowledgement to confirm external execution.

## 3. Receiving data

Choose **one reader** for the 256-character ring buffer. With `OnSerialReceived` subscribers the adapter polls and forwards bytes. Without subscribers, poll `CtlSerialRead(out byte[] bytes)` regularly and check the return value and byte count. A read can contain a partial message or several messages. Buffer data until the expected terminator or frame length is available. Treat an overrun as lost data.

## 4. SerialCommControl

The WinForms panel subscribes to send and receive notifications. ASCII input is encoded as ASCII. HEX input accepts hexadecimal digits, groups them into bytes and pads an odd number of digits with a leading zero. Verify byte boundaries and choose None, CR, LF or CRLF to match the receiver. The panel appends the selected terminator after conversion.

Keep slow processing off the UI thread. Remove any application-owned handlers before releasing the controller. See [laser power control](LaserVirtualUserManual.md) for serial list commands used by a laser adapter.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
