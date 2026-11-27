; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:TrySkipNumericArrays(System.ReadOnlySpan`1[byte],int,int,byref):bool (FullOpts)
; Emitting BLENDED_CODE for generic ARM64 on Apple
; FullOpts code
; optimized code
; fp based frame
; fully interruptible
; No PGO data
; 0 inlinees with PGO data; 3 single block inlinees; 4 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
            stp     fp, lr, [sp, #-0x10]!
            mov     fp, sp
 
G_M000_IG02:                ;; offset=0x0008
            mov     w5, #1
            add     w2, w2, #1
            b       G_M000_IG04
            align   [0 bytes for IG06]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG03:                ;; offset=0x0014
            add     w2, w2, #1
 
G_M000_IG04:                ;; offset=0x0018
            cmp     w2, w1
            bhs     G_M000_IG15
 
G_M000_IG05:                ;; offset=0x0020
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #91
            bne     G_M000_IG07
 
G_M000_IG06:                ;; offset=0x002C
            add     w5, w5, #1
            cmp     w5, w3
            bgt     G_M000_IG15
            add     w2, w2, #1
            cmp     w2, w1
            bhs     G_M000_IG15
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #93
            beq     G_M000_IG12
            cmp     w6, #91
            beq     G_M000_IG06
 
G_M000_IG07:                ;; offset=0x0058
            mov     x6, x0
            sxtw    w7, w1
            sxtw    w8, w2
            cmp     w8, w7
            bhs     G_M000_IG08
            ldrb    w9, [x6, w8, UXTW #2]
            cmp     w9, #45
            bne     G_M000_IG08
            add     w8, w2, #1
 
G_M000_IG08:                ;; offset=0x007C
            cmp     w8, w7
            bhs     G_M000_IG09
            ldrb    w2, [x6, w8, UXTW #2]
            sub     w9, w2, #48
            cmp     w9, #9
            bhi     G_M000_IG09
            add     w8, w8, #1
            cmp     w2, #48
            bne     G_M000_IG20
            cmp     w8, w7
            bhs     G_M000_IG26
            ldrb    w2, [x6, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG26
 
G_M000_IG09:                ;; offset=0x00B8
            mvn     w2, w8
 
G_M000_IG10:                ;; offset=0x00BC
            sxtw    w6, w2
            tbnz    w6, #31, G_M000_IG19
 
G_M000_IG11:                ;; offset=0x00C4
            mov     w2, w6
 
G_M000_IG12:                ;; offset=0x00C8
            cmp     w2, w1
            bhs     G_M000_IG14
            align   [0 bytes for IG13]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG13:                ;; offset=0x00D0
            cmp     w2, w1
            bhs     G_M000_IG43
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #93
            bne     G_M000_IG14
            add     w2, w2, #1
            sub     w5, w5, #1
            cbz     w5, G_M000_IG17
            cmp     w2, w1
            blo     G_M000_IG13
 
G_M000_IG14:                ;; offset=0x00F8
            cmp     w2, w1
            bhs     G_M000_IG15
            cmp     w2, w1
            bhs     G_M000_IG43
            ldrb    w6, [x0, w2, UXTW #2]
            cmp     w6, #44
            beq     G_M000_IG03
 
G_M000_IG15:                ;; offset=0x0114
            str     w2, [x4]
            mov     w0, wzr
 
G_M000_IG16:                ;; offset=0x011C
            ldp     fp, lr, [sp], #0x10
            ret     lr
 
G_M000_IG17:                ;; offset=0x0124
            str     w2, [x4]
            mov     w0, #1
 
G_M000_IG18:                ;; offset=0x012C
            ldp     fp, lr, [sp], #0x10
            ret     lr
 
G_M000_IG19:                ;; offset=0x0134
            mvn     w2, w2
            b       G_M000_IG15
            align   [0 bytes for IG21]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG20:                ;; offset=0x013C
            sub     w2, w1, #8
            cmp     w8, w2
            bgt     G_M000_IG22
            movz    x6, #0x4646
            movk    x6, #0x4646 LSL #16
            movk    x6, #0x4646 LSL #32
            movk    x6, #0x4646 LSL #48
            movz    x7, #0xCFD0
            movk    x7, #0xCFCF LSL #16
            movk    x7, #0xCFCF LSL #32
            movk    x7, #0xCFCF LSL #48
 
G_M000_IG21:                ;; offset=0x0168
            mov     w9, w8
            ldr     x9, [x0, x9]
            add     x10, x9, x6
            add     x9, x9, x7
            orr     x9, x10, x9
            and     x9, x9, #0x8080808080808080
            cbnz    x9, G_M000_IG25
            add     w8, w8, #8
            cmp     w8, w2
            ble     G_M000_IG21
 
G_M000_IG22:                ;; offset=0x0190
            cmp     w8, w1
            bhs     G_M000_IG24
            align   [4 bytes for IG23]
            align   [4 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG23:                ;; offset=0x01A0
            ldrb    w9, [x0, w8, UXTW #2]
            sub     w2, w9, #48
            cmp     w2, #9
            bhi     G_M000_IG24
            add     w8, w8, #1
            cmp     w8, w1
            blo     G_M000_IG23
 
G_M000_IG24:                ;; offset=0x01BC
            b       G_M000_IG26
            align   [0 bytes for IG27]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG25:                ;; offset=0x01C0
            rbit    x6, x9
            clz     x7, x6
            add     w8, w8, w7,  ASR #3
 
G_M000_IG26:                ;; offset=0x01CC
            cmp     w8, w1
            bhs     G_M000_IG32
            ldrb    w2, [x0, w8, UXTW #2]
            cmp     w2, #46
            bne     G_M000_IG32
            add     w8, w8, #1
            cmp     w8, w1
            bhs     G_M000_IG09
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG09
            mov     x2, x0
            add     w8, w8, #1
            sub     w6, w1, #8
            cmp     w8, w6
            bgt     G_M000_IG28
            movz    x7, #0x4646
            movk    x7, #0x4646 LSL #16
            movk    x7, #0x4646 LSL #32
            movk    x7, #0x4646 LSL #48
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
 
G_M000_IG27:                ;; offset=0x0230
            mov     w10, w8
            ldr     x10, [x2, x10]
            add     x11, x10, x7
            add     x10, x10, x9
            orr     x10, x11, x10
            and     x10, x10, #0x8080808080808080
            cbnz    x10, G_M000_IG31
            add     w8, w8, #8
            cmp     w8, w6
            ble     G_M000_IG27
 
G_M000_IG28:                ;; offset=0x0258
            cmp     w8, w1
            bhs     G_M000_IG30
            align   [0 bytes for IG29]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG29:                ;; offset=0x0260
            ldrb    w10, [x0, w8, UXTW #2]
            sub     w6, w10, #48
            cmp     w6, #9
            bhi     G_M000_IG30
            add     w8, w8, #1
            cmp     w8, w1
            blo     G_M000_IG29
 
G_M000_IG30:                ;; offset=0x027C
            b       G_M000_IG32
            align   [0 bytes for IG36]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG31:                ;; offset=0x0280
            rbit    x7, x10
            clz     x9, x7
            add     w8, w8, w9,  ASR #3
 
G_M000_IG32:                ;; offset=0x028C
            cmp     w8, w1
            bhs     G_M000_IG42
            ldrb    w2, [x0, w8, UXTW #2]
            orr     w2, w2, #32
            cmp     w2, #101
            bne     G_M000_IG42
            add     w8, w8, #1
            cmp     w8, w1
            cset    x2, lo
            cbz     w2, G_M000_IG34
            ldrb    w2, [x0, w8, UXTW #2]
            mov     w6, #45
            cmp     w2, #43
            ccmp    w2, w6, z, ne
            beq     G_M000_IG33
            mov     w2, wzr
            b       G_M000_IG34
 
G_M000_IG33:                ;; offset=0x02D0
            mov     w2, #1
 
G_M000_IG34:                ;; offset=0x02D4
            cbz     w2, G_M000_IG35
            add     w8, w8, #1
 
G_M000_IG35:                ;; offset=0x02DC
            cmp     w8, w1
            bhs     G_M000_IG09
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG09
            mov     x2, x0
            add     w8, w8, #1
            sub     w6, w1, #8
            cmp     w8, w6
            bgt     G_M000_IG37
            movz    x7, #0x4646
            movk    x7, #0x4646 LSL #16
            movk    x7, #0x4646 LSL #32
            movk    x7, #0x4646 LSL #48
            movz    x9, #0xCFD0
            movk    x9, #0xCFCF LSL #16
            movk    x9, #0xCFCF LSL #32
            movk    x9, #0xCFCF LSL #48
 
G_M000_IG36:                ;; offset=0x0328
            mov     w10, w8
            ldr     x10, [x2, x10]
            add     x11, x10, x7
            add     x10, x10, x9
            orr     x10, x11, x10
            and     x10, x10, #0x8080808080808080
            cbnz    x10, G_M000_IG41
            add     w8, w8, #8
            cmp     w8, w6
            ble     G_M000_IG36
 
G_M000_IG37:                ;; offset=0x0350
            cmp     w8, w1
            bhs     G_M000_IG39
            tbnz    w8, #31, G_M000_IG40
            align   [4 bytes for IG38]
            align   [0 bytes]
            align   [0 bytes]
            align   [0 bytes]
 
G_M000_IG38:                ;; offset=0x0360
            ldrb    w10, [x0, w8, UXTW #2]
            sub     w2, w10, #48
            cmp     w2, #9
            bhi     G_M000_IG39
            add     w8, w8, #1
            cmp     w8, w1
            blo     G_M000_IG38
 
G_M000_IG39:                ;; offset=0x037C
            b       G_M000_IG42
 
G_M000_IG40:                ;; offset=0x0380
            cmp     w8, w1
            bhs     G_M000_IG43
            ldrb    w2, [x0, w8, UXTW #2]
            sub     w2, w2, #48
            cmp     w2, #9
            bhi     G_M000_IG39
            add     w8, w8, #1
            cmp     w8, w1
            bhs     G_M000_IG39
            b       G_M000_IG40
 
G_M000_IG41:                ;; offset=0x03A8
            rbit    x2, x10
            clz     x2, x2
            add     w8, w8, w2,  ASR #3
 
G_M000_IG42:                ;; offset=0x03B4
            sxtw    w2, w8
            b       G_M000_IG10
 
G_M000_IG43:                ;; offset=0x03BC
            bl      CORINFO_HELP_RNGCHKFAIL
            brk     #0
 
; Total bytes of code 964
