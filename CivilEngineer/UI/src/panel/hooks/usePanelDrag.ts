// <copyright file="usePanelDrag.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/usePanelDrag.ts
// Purpose: keeps the Editor or City panel draggable and restores its saved city position.

import { useCallback, useEffect, useRef, useState, type MouseEvent as ReactMouseEvent } from "react";

type PanelOffset = {
    x: number;
    y: number;
};

type PanelDragState = {
    pointerX: number;
    pointerY: number;
    originX: number;
    originY: number;
    originLeft: number;
    originTop: number;
    originWidth: number;
    originHeight: number;
};

type PanelDragContext = "game" | "editor" | "road";

type PanelPosition = { left: number; top: number };

const sessionPanelOffsets: Record<PanelDragContext, PanelOffset> = {
    game: { x: 0, y: 0 },
    editor: { x: 0, y: 0 },
    road: { x: 0, y: 0 },
};

export const usePanelDrag = (
    context: PanelDragContext,
    origin: PanelPosition,
    savedPosition: PanelPosition | null,
    onPositionChanged: (left: number, top: number) => void,
    layoutRevision?: boolean | number,
) => {
    const [panelOffset, setPanelOffset] = useState<PanelOffset>(() => savedPosition === null
        ? sessionPanelOffsets[context]
        : { x: savedPosition.left - origin.left, y: savedPosition.top - origin.top });

    const [panelDragging, setPanelDragging] = useState(false);

    const panelElementRef = useRef<HTMLDivElement | null>(null);
    const panelDragFrameRef = useRef<number | null>(null);
    const panelDragPendingOffsetRef = useRef(panelOffset);
    const dragCleanupRef = useRef<(() => void) | null>(null);

    useEffect(() => {
        if (context === "editor" || savedPosition === null || dragCleanupRef.current !== null) return;
        const restored = { x: savedPosition.left - origin.left, y: savedPosition.top - origin.top };
        sessionPanelOffsets[context] = restored;
        panelDragPendingOffsetRef.current = restored;
        setPanelOffset(restored);
    }, [context, origin.left, origin.top, savedPosition?.left, savedPosition?.top]);

    useEffect(() => {
        const clamp = () => {
            const rect = panelElementRef.current?.getBoundingClientRect();
            if (rect === undefined || dragCleanupRef.current !== null) return;
            const x = panelDragPendingOffsetRef.current.x + Math.min(0, window.innerWidth - rect.right) - Math.min(0, rect.left);
            const y = panelDragPendingOffsetRef.current.y + Math.min(0, window.innerHeight - rect.bottom) - Math.min(0, rect.top);
            if (x !== panelDragPendingOffsetRef.current.x || y !== panelDragPendingOffsetRef.current.y) {
                panelDragPendingOffsetRef.current = { x, y };
                sessionPanelOffsets[context] = { x, y };
                setPanelOffset({ x, y });
            }
        };
        const frame = window.requestAnimationFrame(clamp);
        const timeout = window.setTimeout(clamp, 150);
        window.addEventListener("resize", clamp);
        return () => {
            window.cancelAnimationFrame(frame);
            window.clearTimeout(timeout);
            window.removeEventListener("resize", clamp);
        };
    }, [context, origin.left, origin.top, savedPosition?.left, savedPosition?.top, layoutRevision]);

    useEffect(() => () => dragCleanupRef.current?.(), []);

    const handlePanelDragStart = useCallback((event: ReactMouseEvent<HTMLDivElement>, onTap?: () => void) => {
        if (event.button !== 0) return;
        event.preventDefault();
        event.stopPropagation();

        const rect = panelElementRef.current?.getBoundingClientRect();
        if (rect === undefined) return;
        dragCleanupRef.current?.();

        const target = event.currentTarget.getBoundingClientRect();
        const offset = panelDragPendingOffsetRef.current;
        const dragState: PanelDragState = {
            pointerX: event.clientX,
            pointerY: event.clientY,
            originX: offset.x,
            originY: offset.y,
            originLeft: rect.left,
            originTop: rect.top,
            originWidth: rect.width,
            originHeight: rect.height,
        };
        let moved = false;

        const applyOffset = () => {
            sessionPanelOffsets[context] = panelDragPendingOffsetRef.current;
            setPanelOffset(panelDragPendingOffsetRef.current);
        };
        const onMove = (mouse: MouseEvent) => {
            const dx = mouse.clientX - dragState.pointerX;
            const dy = mouse.clientY - dragState.pointerY;
            if (!moved) {
                if (dx * dx + dy * dy < 25) return;
                moved = true;
                setPanelDragging(true);
            }
            const left = dragState.originLeft + dx;
            const top = dragState.originTop + dy;
            const right = left + dragState.originWidth;
            const bottom = top + dragState.originHeight;
            panelDragPendingOffsetRef.current = {
                x: dragState.originX + dx + Math.min(0, window.innerWidth - right) - Math.min(0, left),
                y: dragState.originY + dy + Math.min(0, window.innerHeight - bottom) - Math.min(0, top),
            };
            if (panelDragFrameRef.current === null) {
                panelDragFrameRef.current = window.requestAnimationFrame(() => {
                    panelDragFrameRef.current = null;
                    applyOffset();
                });
            }
        };
        const cleanup = () => {
            window.removeEventListener("mousemove", onMove);
            window.removeEventListener("mouseup", onUp);
            window.removeEventListener("blur", onBlur);
            if (panelDragFrameRef.current !== null) {
                window.cancelAnimationFrame(panelDragFrameRef.current);
                panelDragFrameRef.current = null;
            }
            dragCleanupRef.current = null;
        };
        const finish = (tap: boolean) => {
            cleanup();
            if (moved) {
                setPanelDragging(false);
                applyOffset();
                if (context !== "editor") {
                    onPositionChanged(
                        origin.left + panelDragPendingOffsetRef.current.x,
                        origin.top + panelDragPendingOffsetRef.current.y,
                    );
                }
            } else if (tap) {
                onTap?.();
            }
        };
        const onUp = (mouse: MouseEvent) => {
            if (mouse.button !== 0) return;
            onMove(mouse);
            finish(mouse.clientX >= target.left && mouse.clientX <= target.right
                && mouse.clientY >= target.top && mouse.clientY <= target.bottom);
        };
        const onBlur = () => finish(false);

        dragCleanupRef.current = cleanup;
        window.addEventListener("mousemove", onMove);
        window.addEventListener("mouseup", onUp);
        window.addEventListener("blur", onBlur);
    }, [context, onPositionChanged, origin.left, origin.top]);

    return {
        panelOffset,
        panelDragging,
        panelElementRef,
        handlePanelDragStart,
    };
};
