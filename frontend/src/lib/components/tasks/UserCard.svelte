<script lang="ts">
    import type { UserView } from '$lib/api';

    interface Props {
        user: UserView;
        selected?: boolean;
    }

    let { user, selected = false }: Props = $props();
</script>

<div
    class="bg-base-200 card card-border flex w-full max-w-full flex-col gap-2 rounded-xl p-4 ring-offset-2 transition
             {selected ? 'ring-primary ring-2' : 'hover:ring-1'}"
>
    <div class="flex items-center text-center">
        <h2 class="text-lg font-bold">{user.liuId}</h2>
    </div>
</div>
