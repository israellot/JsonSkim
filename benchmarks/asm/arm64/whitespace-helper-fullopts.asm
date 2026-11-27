; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:SkipWhitespaceRun(int):this (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 0 inlinees with PGO data; 1 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x10]!
            mov     fp, sp
 
G_M000_IG02:                ;; offset=0x0008
            ldr     w2, [x0, #0x08]
            ldr     x3, [x0]
            align   [0 bytes for IG03]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG03:                ;; offset=0x0010
            ldrb    w4, [x3, w1, SXTW #2]
            cmp     w4, #32
            beq     G_M000_IG05
 
G_M000_IG04:                ;; offset=0x001C
            sub     w5, w4, #9
            cmp     w5, #1
            ccmp    w4, #13, z, hi
            bne     G_M000_IG09
            b       G_M000_IG06
 
G_M000_IG05:                ;; offset=0x0030
            sub     w4, w2, #8
            cmp     w1, w4
            ble     G_M000_IG07
 
G_M000_IG06:                ;; offset=0x003C
            add     w1, w1, #1
            b       G_M000_IG08
 
G_M000_IG07:                ;; offset=0x0044
            sxtw    x4, w1
            ldr     x4, [x3, x4]
            eor     x4, x4, #0x2020202020202020
            rbit    x4, x4
            clz     x4, x4
            add     w1, w1, w4,  ASR #3
 
G_M000_IG08:                ;; offset=0x005C
            cmp     w1, w2
            blt     G_M000_IG03
 
G_M000_IG09:                ;; offset=0x0064
            str     w1, [x0, #0x18]
 
G_M000_IG10:                ;; offset=0x0068
            ldp     fp, lr, [sp], #0x10
            ret     lr
 
; Total bytes of code 112
