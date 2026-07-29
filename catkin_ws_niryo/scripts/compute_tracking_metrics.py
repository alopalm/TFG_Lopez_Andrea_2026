#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import sys
import json
import numpy as np
import pandas as pd

def rmse(x):
    x = np.asarray(x, dtype=float)
    return np.sqrt(np.mean(np.square(x)))

def main():
    if len(sys.argv) < 2:
        print("Uso: python3 compute_tracking_metrics.py tracking_log_xxx.csv")
        sys.exit(1)

    csv_path = sys.argv[1]
    df = pd.read_csv(csv_path)

    required_cols = [
        "error_x_raw", "error_y_raw", "error_z_raw",
        "error_norm_raw", "dx_cmd", "dy_cmd", "dz_cmd",
        "jog_applied", "in_deadband", "at_limits", "is_static"
    ]
    for col in required_cols:
        if col not in df.columns:
            raise ValueError(f"Falta la columna requerida: {col}")

    ex = df["error_x_raw"].to_numpy()
    ey = df["error_y_raw"].to_numpy()
    ez = df["error_z_raw"].to_numpy()
    en = df["error_norm_raw"].to_numpy()

    metrics = {
        "n_samples": int(len(df)),
        "duration_s": float(df["t_rel"].iloc[-1] - df["t_rel"].iloc[0]) if len(df) > 1 else 0.0,
        "mean_error_m": float(np.mean(en)),
        "rmse_error_m": float(rmse(en)),
        "max_error_m": float(np.max(en)),
        "p95_error_m": float(np.percentile(en, 95)),
        "final_error_m": float(en[-1]),
        "mean_abs_ex_m": float(np.mean(np.abs(ex))),
        "mean_abs_ey_m": float(np.mean(np.abs(ey))),
        "mean_abs_ez_m": float(np.mean(np.abs(ez))),
        "rmse_ex_m": float(rmse(ex)),
        "rmse_ey_m": float(rmse(ey)),
        "rmse_ez_m": float(rmse(ez)),
        "max_abs_ex_m": float(np.max(np.abs(ex))),
        "max_abs_ey_m": float(np.max(np.abs(ey))),
        "max_abs_ez_m": float(np.max(np.abs(ez))),
        "mean_cmd_dx_m": float(np.mean(np.abs(df["dx_cmd"]))),
        "mean_cmd_dy_m": float(np.mean(np.abs(df["dy_cmd"]))),
        "mean_cmd_dz_m": float(np.mean(np.abs(df["dz_cmd"]))),
        "jog_applied_ratio": float(np.mean(df["jog_applied"])),
        "deadband_ratio": float(np.mean(df["in_deadband"])),
        "limits_ratio": float(np.mean(df["at_limits"])),
        "static_ratio": float(np.mean(df["is_static"]))
    }

    out_dir = os.path.dirname(os.path.abspath(csv_path))
    base = os.path.splitext(os.path.basename(csv_path))[0]

    json_path = os.path.join(out_dir, f"{base}_metrics.json")
    txt_path = os.path.join(out_dir, f"{base}_metrics.txt")

    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(metrics, f, indent=4, ensure_ascii=False)

    with open(txt_path, "w", encoding="utf-8") as f:
        f.write("=== MÉTRICAS DE SEGUIMIENTO CARTESIANO ===\n")
        for k, v in metrics.items():
            f.write(f"{k}: {v}\n")

    print(f"Métricas guardadas en:\n- {json_path}\n- {txt_path}")

if __name__ == "__main__":
    main()
