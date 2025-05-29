import type { schemas } from './api';
import type { z } from 'zod';

export type FilterValue = z.infer<typeof schemas.TaskFilteredBy>;
export type SortValue = z.infer<typeof schemas.TaskSortedBy>;
