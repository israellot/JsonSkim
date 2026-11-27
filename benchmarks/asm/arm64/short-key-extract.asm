; Apple M3 Max, .NET 10.0.3, ARM64 FullOpts. Excerpts from the emitted Tweet reader.
; Baseline, unescaped "id" path:
            cmp     w23, #2
            bne     G_M000_IG68
 
G_M000_IG65:                ;; offset=0x07A8
            movz    x0, #0xC570
            movk    x0, #116 LSL #16
            movk    x0, #1 LSL #32
            ldrh    w1, [x21]
            ldrh    w0, [x0]
            cmp     w1, w0
            cset    x0, eq
 
G_M000_IG66:                ;; offset=0x07C4
            cbz     w0, G_M000_IG69

; Short-key experiment, same input:
            cmp     w23, #2
            bne     G_M000_IG66
            ldrh    w0, [x21]
            mov     w1, #0x6469
            cmp     w0, w1
            beq     G_M000_IG64
