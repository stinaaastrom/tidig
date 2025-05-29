import type { z } from "zod";
import type { schemas } from "./api";

export type FilterValue = z.infer<typeof schemas.TaskFilteredBy>
export type SortValue = z.infer<typeof schemas.TaskSortedBy>;