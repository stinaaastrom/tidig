// const quotes = [
// 	'A leader leads by example not by force.',
// 	'All warfare is based on deception.',
// 	'If fighting is sure to result in victory, then you must fight.',
// 	'To a surrounded enemy, you must leave a way of escape.',
// 	'To know your Enemy, you must become your Enemy.',
// 	'Opportunities multiply as they are seized.',
// 	'Pretend inferiority and encourage his arrogance.',
// 	'Build your opponent a golden bridge to retreat across.',
// 	'Swift as the wind. Quiet as the forest. Conquer like the fire. Steady as the mountain.',
// 	'There is no instance of a nation benefitting from prolonged warfare.',
// 	'He who knows when he can fight and when he cannot will be victorious.'
// ];

const quotes = [
	{ text: 'The only way to do great work is to love what you do.', author: 'Steve Jobs' },
	{ text: 'In the middle of difficulty lies opportunity.', author: 'Albert Einstein' },
	{ text: 'Be the change that you wish to see in the world.', author: 'Mahatma Gandhi' },
	{
		text: 'The future belongs to those who believe in the beauty of their dreams.',
		author: 'Eleanor Roosevelt'
	},
	{ text: 'It does not matter how slowly you go as long as you do not stop.', author: 'Confucius' },
	{
		text: 'Success is not final, failure is not fatal: It is the courage to continue that counts.',
		author: 'Winston Churchill'
	},
	{ text: "You miss 100% of the shots you don't take.", author: 'Wayne Gretzky' },
	{ text: 'The best way to predict the future is to create it.', author: 'Peter Drucker' },
	{ text: 'Do what you can, with what you have, where you are.', author: 'Theodore Roosevelt' },
	{ text: "Life is what happens when you're busy making other plans.", author: 'John Lennon' },
	{
		text: 'The greatest glory in living lies not in never falling, but in rising every time we fall.',
		author: 'Nelson Mandela'
	},
	{
		text: 'To be yourself in a world that is constantly trying to make you something else is the greatest accomplishment.',
		author: 'Ralph Waldo Emerson'
	},
	{
		text: "I have not failed. I've just found 10,000 ways that won't work.",
		author: 'Thomas Edison'
	},
	{
		text: 'The only limit to our realization of tomorrow will be our doubts of today.',
		author: 'Franklin D. Roosevelt'
	},
	{ text: 'It is never too late to be what you might have been.', author: 'George Eliot' },
	{
		text: 'What you get by achieving your goals is not as important as what you become by achieving your goals.',
		author: 'Zig Ziglar'
	},
	{ text: 'The journey of a thousand miles begins with one step.', author: 'Lao Tzu' },
	{ text: 'You must be the change you wish to see in the world.', author: 'Mahatma Gandhi' },
	{ text: 'Dream big and dare to fail.', author: 'Norman Vaughan' },
	{
		text: 'What lies behind us and what lies before us are tiny matters compared to what lies within us.',
		author: 'Ralph Waldo Emerson'
	},
	{
		text: "Don't judge each day by the harvest you reap but by the seeds that you plant.",
		author: 'Robert Louis Stevenson'
	},
	{
		text: 'The only person you are destined to become is the person you decide to be.',
		author: 'Ralph Waldo Emerson'
	},
	{ text: "Everything you've ever wanted is on the other side of fear.", author: 'George Addair' },
	{
		text: 'We are what we repeatedly do. Excellence, then, is not an act, but a habit.',
		author: 'Aristotle'
	},
	{ text: 'The mind is everything. What you think you become.', author: 'Buddha' },
	{ text: 'Strive not to be a success, but rather to be of value.', author: 'Albert Einstein' },
	{
		text: 'You are never too old to set another goal or to dream a new dream.',
		author: 'C.S. Lewis'
	},
	{ text: 'The secret of getting ahead is getting started.', author: 'Mark Twain' },
	{
		text: 'Happiness is not something ready-made. It comes from your own actions.',
		author: 'Dalai Lama'
	},
	{
		text: 'Do not go where the path may lead, go instead where there is no path and leave a trail.',
		author: 'Ralph Waldo Emerson'
	},
	{
		text: 'The best time to plant a tree was 20 years ago. The second best time is now.',
		author: 'Chinese Proverb'
	},
	{
		text: 'If you want to lift yourself up, lift up someone else.',
		author: 'Booker T. Washington'
	},
	{
		text: "Your time is limited, don't waste it living someone else's life.",
		author: 'Steve Jobs'
	},
	{
		text: "It's not whether you get knocked down, it's whether you get up.",
		author: 'Vince Lombardi'
	},
	{ text: "Believe you can and you're halfway there.", author: 'Theodore Roosevelt' },
	{ text: 'The only true wisdom is in knowing you know nothing.', author: 'Socrates' },
	{
		text: 'Keep your face always toward the sunshine—and shadows will fall behind you.',
		author: 'Walt Whitman'
	},
	{
		text: 'Success is to be measured not so much by the position that one has reached in life as by the obstacles which he has overcome.',
		author: 'Booker T. Washington'
	},
	{ text: 'The harder I work, the luckier I get.', author: 'Samuel Goldwyn' },
	{ text: "Don't let yesterday take up too much of today.", author: 'Will Rogers' },
	{
		text: "You can't use up creativity. The more you use, the more you have.",
		author: 'Maya Angelou'
	},
	{ text: 'Act as if what you do makes a difference. It does.', author: 'William James' },
	{
		text: 'The purpose of life is to live it, to taste experience to the utmost, to reach out eagerly and without fear for newer and richer experience.',
		author: 'Eleanor Roosevelt'
	},
	{ text: "If you don't stand for something, you will fall for anything.", author: 'Malcolm X' },
	{ text: 'The greatest wealth is to live content with little.', author: 'Plato' },
	{
		text: 'Challenges are what make life interesting and overcoming them is what makes life meaningful.',
		author: 'Joshua J. Marine'
	},
	{
		text: 'The only thing necessary for the triumph of evil is for good men to do nothing.',
		author: 'Edmund Burke'
	},
	{ text: 'Life is either a daring adventure or nothing at all.', author: 'Helen Keller' },
	{
		text: 'To succeed in life, you need two things: ignorance and confidence.',
		author: 'Mark Twain'
	},
	{ text: 'No one can make you feel inferior without your consent.', author: 'Eleanor Roosevelt' }
];

const LEFT_SHIFT = 5;
const hashString = (str: string) => {
	let hash = 0;
	for (let i = 0; i < str.length; i++) {
		hash = (hash << LEFT_SHIFT) - hash + str.charCodeAt(i);
		hash |= 0;
	}
	return Math.abs(hash);
};

const getRandomQuote = (seed: string) => quotes[hashString(seed) % quotes.length];

export { getRandomQuote };
