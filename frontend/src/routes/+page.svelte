<script lang="ts">
    import { enhance } from '$app/forms';
	import type { PageProps } from './$types';
	let { data }: PageProps = $props();
</script>

<div class="h-screen">
    <div class="flex flex-row h-full">
        <div class="flex h-full w-full bg-amber-300 items-center justify-center">
            <form use:enhance  class="flex flex-col gap-1" method="POST" action="?/report"
            onsubmit={(event) => {event.preventDefault()}}
            >
                <div>
                    <label for="time">TIME: </label>
                    <input class="bg-white" type="time" name="time" required>
                </div>
                <button class="bg-white hover:cursor-pointer hover:bg-gray-200" type="submit">SUBMIT</button>
            </form>
        </div>
        <div class="flex flex-col gap-0.5 h-full w-full bg-amber-600 items-center justify-center">
        </div>
    </div>
</div>