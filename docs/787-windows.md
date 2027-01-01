# 787 passenger windows

The 787-8, 787-9 and 787-10 use electronic tint throughout the passenger cabin. There is no sliding blind to lower.

1. Open **Explore cabin** and walk or sit next to a window.
2. Click the **upper light half** of the round switch to lighten the glass or the **lower dark half** to darken it. The blue dot indicates the selected level. The tint takes a moment to catch up.
3. You can also click directly on the pane. Left click darkens it. Right click lightens it. Release without dragging to avoid rotating the view.
4. For a uniform cabin, select **Dim all windows** or **Clear all windows** on the **Flight** panel. Each window remains individually adjustable.

The save stores the destination setting of each pane. Switching between the flight deck and the cabin preserves those settings. A full sweep takes about 2.5 seconds of unpaused update time. Timing and colour are simulation choices. The darkest level retains a faint view through the glass. The windscreen and both [HUD combiners](787-hud.md) use their own materials.

![787-9 cabin windows](../Pics/787-9-dimming.png)

![787-9 switch detail](../Pics/787-9-rocker.png)

![Five selected levels on the outside of the 787-9](../Pics/787-9-outside-tint.png)

## Implementation and references

The rounded liner and nearly straight rails are based on [787 presentation photos](https://modellismosalento.it/it/eventi-e-news/eventi-e-mostre/194-presentazione-per-litalia-del-boeing-787-dreamliner.html). The layout follows the recessed two-tone switch and curved row of indicators visible in this [Air Canada cabin photograph and review](https://princeoftravel.com/reviews/air-canada-787-business-class-toronto-buenos-aires/). [Gentex](https://www.gentex.com/products-technology/aerospace/electronically-dimmable-windows/) describes maintaining an outside view while reducing light transmission. The mod uses a transparent tinted layer. It does not simulate electrical chemistry or compute changes to cabin illumination.

The near model uses a single mesh for the inner and outer films. Its outward face sits over the shell's background glass so that hiding the passenger interior keeps the tint visible. The far silhouette omits this detail. Indicators and surfaces share a small texture. Its pixels change at up to 20 Hz during transitions and stay untouched at rest. If no supported transparency shader is available, the tint film is omitted to preserve the view.
