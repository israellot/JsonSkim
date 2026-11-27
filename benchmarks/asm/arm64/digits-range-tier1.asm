; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:TrySkipNumericArrays(System.ReadOnlySpan`1[byte],int,int,byref):bool (Tier1)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; Tier1 code
; optimized code
; optimized using Dynamic PGO
; fp based frame
; fully interruptible
; with Dynamic PGO: fgCalledCount is 100
; 4 inlinees with PGO data; 3 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x10]!
            mov     fp, sp
 
G_M000_IG02:                ;; offset=0x0008
            mov     w5, #1
            add     w2, w2, #1
            b       G_M000_IG19
            align   [0 bytes for IG06]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG03:                ;; offset=0x0014
            mov     x6, x0
            sxtw    w7, w1
            sxtw    w8, w2
            cmp     w8, w7
            bhs     G_M000_IG05
            ldrb    w9, [x6, w8, UXTW #2]
            cmp     w9, #45
            bne     G_M000_IG05
 
G_M000_IG04:                ;; offset=0x0034
            add     w8, w2, #1
 
G_M000_IG05:                ;; offset=0x0038
            cmp     w8, w7
            bhs     G_M000_IG37
            ldrb    w2, [x6, w8, UXTW #2]
            sub     w9, w2, #48
            cmp     w9, #9
            bhi     G_M000_IG37
            add     w8, w8, #1
            cmp     w2, #48
            beq     G_M000_IG42
            sub     w7, w1, #8
            cmp     w8, w7
            bgt     G_M000_IG38
            movz    x2, #0x4646
            movk    x2, #0x4646 LSL #16
            movk    x2, #0x4646 LSL #32
            movk    x2, #0x4646 LSL #48
            movz    x7, #0xCFD0
            movk    x7, #0xCFCF LSL #16
            movk    x7, #0xCFCF LSL #32
            movk    x7, #0xCFCF LSL #48
 
G_M000_IG06:                ;; offset=0x0088
            mov     w6, w8
            ldr     x6, [x0, x6]
            add     x9, x6, x2
            add     x6, x6, x7
            orr     x6, x9, x6
            and     x6, x6, #0x8080808080808080
            cbz     x6, G_M000_IG25
 
G_M000_IG07:                ;; offset=0x00A4
            rbit    x2, x6
            clz     x7, x2
            add     w8, w8, w7,  ASR #3
 
G_M000_IG08:                ;; offset=0x00B0
            cmp     w8, w1
            bhs     G_M000_IG11
            ldrb    w2, [x0, w8, UXTW #2]
            cmp     w2, #46
            bne     G_M000_IG11
            add     w8, w8, #1
            cmp     w8, w1
            bhs     G_M000_IG37
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG37
            mov     x2, x0
            add     w8, w8, #1
            sub     w6, w1, #8
            cmp     w8, w6
            bgt     G_M000_IG43
            movz    x6, #0x4646
            movk    x6, #0x4646 LSL #16
            movk    x6, #0x4646 LSL #32
            movk    x6, #0x4646 LSL #48
            movz    x7, #0xCFD0
            movk    x7, #0xCFCF LSL #16
            movk    x7, #0xCFCF LSL #32
            movk    x7, #0xCFCF LSL #48
            align   [0 bytes for IG09]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG09:                ;; offset=0x0114
            mov     w9, w8
            ldr     x9, [x2, x9]
            add     x10, x9, x6
            add     x9, x9, x7
            orr     x9, x10, x9
            and     x9, x9, #0x8080808080808080
            cbz     x9, G_M000_IG26
 
G_M000_IG10:                ;; offset=0x0130
            rbit    x6, x9
            clz     x7, x6
            add     w8, w8, w7,  ASR #3
 
G_M000_IG11:                ;; offset=0x013C
            cmp     w8, w1
            bhs     G_M000_IG12
            ldrb    w2, [x0, w8, UXTW #2]
            orr     w2, w2, #32
            cmp     w2, #101
            beq     G_M000_IG47
 
G_M000_IG12:                ;; offset=0x0154
            sxtw    w2, w8
 
G_M000_IG13:                ;; offset=0x0158
            sxtw    w6, w2
            tbnz    w6, #31, G_M000_IG30
 
G_M000_IG14:                ;; offset=0x0160
            cmp     w6, w1
            bhs     G_M000_IG16
            align   [0 bytes for IG15]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG15:                ;; offset=0x0168
            ldrb    w2, [x0, w6, UXTW #2]
            cmp     w2, #93
            beq     G_M000_IG28
 
G_M000_IG16:                ;; offset=0x0174
            cmp     w6, w1
            bhs     G_M000_IG36
 
G_M000_IG17:                ;; offset=0x017C
            ldrb    w2, [x0, w6, UXTW #2]
            cmp     w2, #44
            bne     G_M000_IG35
 
G_M000_IG18:                ;; offset=0x0188
            add     w6, w6, #1
            mov     w2, w6
 
G_M000_IG19:                ;; offset=0x0190
            cmp     w2, w1
            bhs     G_M000_IG31
 
G_M000_IG20:                ;; offset=0x0198
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #91
            bne     G_M000_IG03
            align   [0 bytes for IG21]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG21:                ;; offset=0x01A4
            add     w5, w5, #1
            cmp     w5, w3
            bgt     G_M000_IG31
 
G_M000_IG22:                ;; offset=0x01B0
            add     w2, w2, #1
            cmp     w2, w1
            bhs     G_M000_IG31
 
G_M000_IG23:                ;; offset=0x01BC
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #93
            beq     G_M000_IG27
 
G_M000_IG24:                ;; offset=0x01C8
            cmp     w6, #91
            beq     G_M000_IG21
            b       G_M000_IG03
 
G_M000_IG25:                ;; offset=0x01D4
            add     w8, w8, #8
            sub     w6, w1, #8
            cmp     w8, w6
            ble     G_M000_IG06
            b       G_M000_IG38
 
G_M000_IG26:                ;; offset=0x01E8
            add     w8, w8, #8
            sub     w9, w1, #8
            cmp     w8, w9
            ble     G_M000_IG09
            b       G_M000_IG43
 
G_M000_IG27:                ;; offset=0x01FC
            mov     w6, w2
            b       G_M000_IG14
 
G_M000_IG28:                ;; offset=0x0204
            add     w6, w6, #1
            sub     w5, w5, #1
            cbz     w5, G_M000_IG33
 
G_M000_IG29:                ;; offset=0x0210
            cmp     w6, w1
            bhs     G_M000_IG16
            b       G_M000_IG15
 
G_M000_IG30:                ;; offset=0x021C
            mvn     w6, w2
            mov     w2, w6
 
G_M000_IG31:                ;; offset=0x0224
            str     w2, [x4]
            mov     w0, wzr
 
G_M000_IG32:                ;; offset=0x022C
            ldp     fp, lr, [sp], #0x10
            ret     lr
 
G_M000_IG33:                ;; offset=0x0234
            str     w6, [x4]
            mov     w0, #1
 
G_M000_IG34:                ;; offset=0x023C
            ldp     fp, lr, [sp], #0x10
            ret     lr
 
G_M000_IG35:                ;; offset=0x0244
            mov     w2, w6
            b       G_M000_IG31
 
G_M000_IG36:                ;; offset=0x024C
            mov     w2, w6
            b       G_M000_IG31
 
G_M000_IG37:                ;; offset=0x0254
            mvn     w2, w8
            b       G_M000_IG13
 
G_M000_IG38:                ;; offset=0x025C
            cmp     w8, w1
            bhs     G_M000_IG41
            b       G_M000_IG40
 
G_M000_IG39:                ;; offset=0x0268
            add     w8, w8, #1
            b       G_M000_IG38
 
G_M000_IG40:                ;; offset=0x0270
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG39
 
G_M000_IG41:                ;; offset=0x0280
            b       G_M000_IG08
 
G_M000_IG42:                ;; offset=0x0284
            cmp     w8, w7
            bhs     G_M000_IG08
            ldrb    w2, [x6, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG37
            b       G_M000_IG08
 
G_M000_IG43:                ;; offset=0x02A0
            cmp     w8, w1
            bhs     G_M000_IG46
            b       G_M000_IG45
 
G_M000_IG44:                ;; offset=0x02AC
            add     w8, w8, #1
            b       G_M000_IG43
 
G_M000_IG45:                ;; offset=0x02B4
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG44
 
G_M000_IG46:                ;; offset=0x02C4
            b       G_M000_IG11
 
G_M000_IG47:                ;; offset=0x02C8
            add     w8, w8, #1
            cmp     w8, w1
            cset    x2, lo
            cbz     w2, G_M000_IG49
            ldrb    w2, [x0, w8, UXTW #2]
            mov     w6, #45
            cmp     w2, #43
            ccmp    w2, w6, z, ne
            bne     G_M000_IG48
            mov     w2, #1
            b       G_M000_IG49
 
G_M000_IG48:                ;; offset=0x02F4
            mov     w2, wzr
 
G_M000_IG49:                ;; offset=0x02F8
            cbz     w2, G_M000_IG50
            add     w8, w8, #1
 
G_M000_IG50:                ;; offset=0x0300
            cmp     w8, w1
            bhs     G_M000_IG37
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG37
            mov     x2, x0
            add     w8, w8, #1
            b       G_M000_IG52
 
G_M000_IG51:                ;; offset=0x0324
            mov     w6, w8
            ldr     x6, [x2, x6]
            movz    x7, #0x4646
            movk    x7, #0x4646 LSL #16
            movk    x7, #0x4646 LSL #32
            movk    x7, #0x4646 LSL #48
            add     x7, x6, x7
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
            add     x6, x6, x9
            orr     x6, x7, x6
            and     x6, x6, #0x8080808080808080
            cbnz    x6, G_M000_IG53
            add     w8, w8, #8
 
G_M000_IG52:                ;; offset=0x0364
            sub     w6, w1, #8
            cmp     w8, w6
            ble     G_M000_IG51
            b       G_M000_IG54
 
G_M000_IG53:                ;; offset=0x0374
            rbit    x2, x6
            clz     x2, x2
            add     w8, w8, w2,  ASR #3
            b       G_M000_IG57
 
G_M000_IG54:                ;; offset=0x0384
            cmp     w8, w1
            bhs     G_M000_IG57
            b       G_M000_IG56
 
G_M000_IG55:                ;; offset=0x0390
            add     w8, w8, #1
            b       G_M000_IG54
 
G_M000_IG56:                ;; offset=0x0398
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bls     G_M000_IG55
 
G_M000_IG57:                ;; offset=0x03A8
            b       G_M000_IG12
 
; Total bytes of code 940
