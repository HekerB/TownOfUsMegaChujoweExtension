using System;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace TouMegaChujoweExtension.Modules;

[RegisterInIl2Cpp]
public sealed class JokerCloneControlComponent(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    public byte OwnerId { get; set; }
    public byte AppearanceId { get; set; }
}
