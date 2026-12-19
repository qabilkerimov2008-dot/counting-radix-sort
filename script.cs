// Tailwind Configuration
tailwind.config = {
  darkMode: 'class',
  theme: {
    extend: {
      fontFamily: {
        sans: ['Inter', 'sans-serif'],
        mono: ['JetBrains Mono', 'monospace'],
      }
    }
  }
};

// =========================================================================
// 1. SLIDE PRESENTATION CONTROLLER (8 MANDATORY SECTIONS)
// =========================================================================
const SLIDE_TITLES = [
  "1. The Problem",
  "2. How It Works",
  "3. Step-by-Step Example",
  "4. Interactive Visualizer",
  "5. Python Code",
  "6. Complexity & Limits",
  "7. Comparison & Real-World Use",
  "8. Self-Check Quiz & Sources"
];

let currentSlide = 0;

function goToSlide(index) {
  if (index < 0 || index >= SLIDE_TITLES.length) return;
  currentSlide = index;

  for (let i = 0; i < SLIDE_TITLES.length; i++) {
    const sec = document.getElementById(`slide-${i}`);
    const pill = document.getElementById(`nav-pill-${i}`);
    if (i === currentSlide) {
      sec.classList.remove('hidden');
      sec.classList.add('slide-enter');
      pill.className = 'nav-pill px-2.5 py-1.5 rounded-lg text-xs font-semibold whitespace-nowrap transition-all bg-emerald-500/15 text-emerald-400 border border-emerald-500/40';
    } else {
      sec.classList.add('hidden');
      sec.classList.remove('slide-enter');
      pill.className = 'nav-pill px-2.5 py-1.5 rounded-lg text-xs font-medium whitespace-nowrap transition-all text-slate-400 hover:text-slate-200 border border-transparent';
    }
  }

  const pct = ((currentSlide + 1) / SLIDE_TITLES.length) * 100;
  document.getElementById('top-progress-bar').style.width = `${pct}%`;
  document.getElementById('slide-counter-badge').textContent = `Slide ${currentSlide + 1} / ${SLIDE_TITLES.length}`;
  document.getElementById('footer-slide-title').textContent = SLIDE_TITLES[currentSlide];

  document.getElementById('prev-slide-btn').disabled = currentSlide === 0;
  document.getElementById('next-slide-btn').disabled = currentSlide === SLIDE_TITLES.length - 1;
  document.getElementById('next-slide-btn').classList.toggle('opacity-40', currentSlide === SLIDE_TITLES.length - 1);

  if (currentSlide !== 3) {
    stopAutoPlay();
  } else {
    updateComplexitySim();
  }
  window.scrollTo({ top: 0, behavior: 'smooth' });
}

function nextSlide() {
  if (currentSlide < SLIDE_TITLES.length - 1) goToSlide(currentSlide + 1);
}

function prevSlide() {
  if (currentSlide > 0) goToSlide(currentSlide - 1);
}

// =========================================================================
// 2. INTERACTIVE VISUALIZER WITH FULL STEP HISTORY (NEXT & PREVIOUS)
// =========================================================================
let currentAlgorithm = 'radix';
let baseArray = [170, 45, 75, 90, 802, 24, 2];
let autoPlayTimer = null;

let radixHistory = [];
let radixState = {};

let countingHistory = [];
let countingState = {};

const PLACE_LABELS = [
  "1s Place (10⁰)",
  "10s Place (10¹)",
  "100s Place (10²)",
  "1000s Place (10³)"
];

function cloneState(obj) {
  return JSON.parse(JSON.stringify(obj));
}

function selectAlgorithm(algo) {
  stopAutoPlay();
  currentAlgorithm = algo;
  const radixBtn = document.getElementById('algo-radix-btn');
  const countingBtn = document.getElementById('algo-counting-btn');

  if (algo === 'radix') {
    radixBtn.className = 'px-3.5 py-2 rounded-xl text-xs sm:text-sm font-semibold transition-all bg-sky-500/15 text-sky-300 border border-sky-500/40';
    countingBtn.className = 'px-3.5 py-2 rounded-xl text-xs sm:text-sm font-medium transition-all bg-slate-900/80 text-slate-400 border border-slate-800 hover:text-slate-200';
    document.getElementById('radix-workspace').classList.remove('hidden');
    document.getElementById('counting-workspace').classList.add('hidden');
  } else {
    countingBtn.className = 'px-3.5 py-2 rounded-xl text-xs sm:text-sm font-semibold transition-all bg-emerald-500/15 text-emerald-300 border border-emerald-500/40';
    radixBtn.className = 'px-3.5 py-2 rounded-xl text-xs sm:text-sm font-medium transition-all bg-slate-900/80 text-slate-400 border border-slate-800 hover:text-slate-200';
    document.getElementById('counting-workspace').classList.remove('hidden');
    document.getElementById('radix-workspace').classList.add('hidden');
  }
  resetVisualizer();
}

function showFeedback(msg) {
  const el = document.getElementById('input-feedback');
  el.textContent = msg;
  el.classList.remove('hidden');
  setTimeout(() => el.classList.add('hidden'), 4000);
}

function applyCustomArray() {
  stopAutoPlay();
  const raw = document.getElementById('custom-array-input').value;
  const parts = raw.split(/[\s,]+/).filter(Boolean);
  const parsed = [];

  for (const p of parts) {
    const num = Number(p);
    if (!Number.isInteger(num) || num < 0 || num > 9999) {
      showFeedback('Please enter non-negative integers between 0 and 9999.');
      return;
    }
    parsed.push(num);
  }

  if (parsed.length < 2 || parsed.length > 12) {
    showFeedback('Please enter between 2 and 12 numbers for clear visualization.');
    return;
  }

  if (currentAlgorithm === 'counting' && Math.max(...parsed) > 15) {
    showFeedback('Tip: Counting Sort displays keys 0..15 best; values above 20 are capped visually.');
  }

  baseArray = parsed;
  resetVisualizer();
}

function loadPreset(type) {
  stopAutoPlay();
  if (type === 'default') {
    baseArray = currentAlgorithm === 'radix'
      ? [170, 45, 75, 90, 802, 24, 2]
      : [4, 2, 2, 8, 3, 3, 1];
  } else {
    baseArray = Array.from({ length: 7 }, () => {
      if (currentAlgorithm === 'radix') {
        const scale = [10, 100, 1000][Math.floor(Math.random() * 3)];
        return Math.floor(Math.random() * scale);
      }
      return Math.floor(Math.random() * 10);
    });
  }
  document.getElementById('custom-array-input').value = baseArray.join(', ');
  resetVisualizer();
}

function resetVisualizer() {
  stopAutoPlay();
  if (currentAlgorithm === 'radix') {
    initRadixState();
    renderRadix();
  } else {
    initCountingState();
    renderCounting();
  }
  updateHistoryButtons();
}

function updateHistoryButtons() {
  const hasHistory = currentAlgorithm === 'radix' ? radixHistory.length > 0 : countingHistory.length > 0;
  const isDone = currentAlgorithm === 'radix' ? radixState.phase === 'done' : countingState.phase === 'done';
  document.getElementById('prev-step-btn').disabled = !hasHistory;
  document.getElementById('next-step-btn').disabled = isDone;
  document.getElementById('next-step-btn').classList.toggle('opacity-40', isDone);
}

// --- RADIX SORT STATE & STEPPER ---
function initRadixState() {
  const maxVal = Math.max(...baseArray);
  const maxDigits = maxVal === 0 ? 1 : Math.floor(Math.log10(maxVal)) + 1;
  radixHistory = [];
  radixState = {
    array: [...baseArray],
    buckets: Array.from({ length: 10 }, () => []),
    digitIndex: 0,
    maxDigits: maxDigits,
    phase: 'distribute',
    currentIndex: 0,
    placedMask: Array(baseArray.length).fill(false),
    collectBucketIdx: 0,
    collectedArray: [],
    stepCount: 0,
    lastBucket: -1,
    explanation: 'Press <span class="text-emerald-400 font-bold">Next Step →</span> to place the first element into its matching digit bucket.'
  };
}

function stepRadix() {
  if (radixState.phase === 'done') {
    stopAutoPlay();
    return;
  }

  radixHistory.push(cloneState(radixState));
  const st = radixState;
  st.stepCount++;

  const exp = Math.pow(10, st.digitIndex);
  const placeName = PLACE_LABELS[st.digitIndex] || `10^${st.digitIndex} Place`;

  if (st.phase === 'distribute') {
    const val = st.array[st.currentIndex];
    const digit = Math.floor(val / exp) % 10;

    st.buckets[digit].push(val);
    st.placedMask[st.currentIndex] = true;
    st.lastBucket = digit;

    st.explanation =
      `<span class="text-sky-400 font-mono font-bold">[${placeName}]</span> ` +
      `Inspecting <span class="text-white font-mono font-bold">${val}</span>: digit is ` +
      `<span class="text-emerald-400 font-mono font-bold">${digit}</span> → dropped into ` +
      `<span class="px-1.5 py-0.5 rounded bg-emerald-500/15 text-emerald-300 font-mono border border-emerald-500/30">Bucket [${digit}]</span>.`;

    st.currentIndex++;
    if (st.currentIndex >= st.array.length) {
      st.phase = 'collect';
      st.collectBucketIdx = 0;
      st.collectedArray = [];
    }
  } else if (st.phase === 'collect') {
    while (st.collectBucketIdx < 10 && st.buckets[st.collectBucketIdx].length === 0) {
      st.collectBucketIdx++;
    }

    if (st.collectBucketIdx < 10) {
      const bIdx = st.collectBucketIdx;
      const items = [...st.buckets[bIdx]];
      st.collectedArray.push(...items);
      st.buckets[bIdx] = [];
      st.lastBucket = bIdx;

      st.explanation =
        `<span class="text-amber-300 font-mono font-bold">[Collect FIFO]</span> ` +
        `Emptied <span class="text-emerald-400 font-mono font-bold">Bucket [${bIdx}]</span> ` +
        `(<span class="text-white font-mono">[${items.join(', ')}]</span>) back into the working array.`;

      st.collectBucketIdx++;
    }

    if (!st.buckets.some(b => b.length > 0)) {
      st.array = [...st.collectedArray];
      st.digitIndex++;

      if (st.digitIndex >= st.maxDigits) {
        st.phase = 'done';
        st.lastBucket = -1;
        st.explanation =
          `<span class="text-emerald-400 font-bold">✓ Radix Sort Complete!</span> ` +
          `All ${st.maxDigits} digit passes finished. The array is completely sorted without a single pairwise comparison.`;
        stopAutoPlay();
      } else {
        st.phase = 'distribute';
        st.currentIndex = 0;
        st.placedMask = Array(st.array.length).fill(false);
      }
    }
  }

  renderRadix();
  updateHistoryButtons();
}

function highlightDigit(num, digitIndex, isActive) {
  const str = String(num);
  const pos = str.length - 1 - digitIndex;
  if (pos < 0) {
    return `<span class="text-slate-500 text-xs mr-0.5 border-b border-emerald-400/70">0</span><span>${str}</span>`;
  }
  return str.split('').map((ch, idx) => {
    if (idx === pos) {
      return `<span class="${isActive ? 'text-[#05100c] bg-emerald-400 px-1 rounded font-extrabold' : 'text-emerald-400 underline decoration-2 underline-offset-4 font-extrabold'}">${ch}</span>`;
    }
    return `<span>${ch}</span>`;
  }).join('');
}

function renderRadix() {
  const st = radixState;
  document.getElementById('step-explanation').innerHTML = st.explanation;
  document.getElementById('radix-step-counter').textContent = `Step ${st.stepCount}`;
  document.getElementById('radix-pass-badge').textContent = st.phase === 'done'
    ? 'Completed ✓'
    : `Pass ${st.digitIndex + 1} of ${st.maxDigits}: ${PLACE_LABELS[st.digitIndex] || ''}`;

  const phaseBadge = document.getElementById('radix-phase-badge');
  if (st.phase === 'distribute') {
    phaseBadge.textContent = '1. Distribute to Buckets';
    phaseBadge.className = 'text-xs sm:text-sm font-mono font-semibold text-emerald-400';
  } else if (st.phase === 'collect') {
    phaseBadge.textContent = '2. Collect Buckets (0 → 9)';
    phaseBadge.className = 'text-xs sm:text-sm font-mono font-semibold text-amber-300';
  } else {
    phaseBadge.textContent = 'Sorted ✓';
    phaseBadge.className = 'text-xs sm:text-sm font-mono font-semibold text-sky-400';
  }

  const arrEl = document.getElementById('radix-array-container');
  const displayArr = st.phase === 'collect' ? st.collectedArray : st.array;
  if (displayArr.length === 0 && st.phase === 'collect') {
    arrEl.innerHTML = `<span class="text-xs font-mono text-slate-500 italic">Collecting elements from buckets 0 to 9...</span>`;
  } else {
    arrEl.innerHTML = displayArr.map((val, idx) => {
      const isDist = st.phase === 'distribute';
      const isCurr = isDist && idx === st.currentIndex;
      const isPlaced = isDist && st.placedMask[idx];

      let cls = 'bg-[#090d16] border-slate-700 text-slate-200';
      if (st.phase === 'done') cls = 'bg-emerald-500/10 border-emerald-500/50 text-emerald-200 neon-green';
      else if (isCurr) cls = 'bg-sky-500/15 border-sky-400 text-white scale-105 neon-blue';
      else if (isPlaced) cls = 'bg-[#090d16]/40 border-slate-800 text-slate-600 opacity-40';

      return `
        <div class="px-3.5 py-2 rounded-xl border font-mono text-base font-bold transition-all flex flex-col items-center min-w-[60px] ${cls}">
          <div>${st.phase === 'done' ? val : highlightDigit(val, st.digitIndex, isCurr)}</div>
          <span class="text-[10px] font-normal text-slate-500">[${idx}]</span>
        </div>
      `;
    }).join('');
  }

  document.getElementById('radix-buckets-grid').innerHTML = st.buckets.map((items, bIdx) => {
    const active = bIdx === st.lastBucket;
    const boxCls = active ? 'border-emerald-400/70 bg-emerald-500/5 neon-green' : 'border-slate-800 bg-[#090d16]/90';
    const itemsHtml = items.length === 0
      ? `<div class="h-full flex items-center justify-center text-[11px] font-mono text-slate-600 py-3">empty</div>`
      : items.map((item, i) => {
          const newest = active && i === items.length - 1 && st.phase !== 'collect';
          return `
            <div class="w-full py-1 px-2 rounded-lg text-center font-mono text-xs sm:text-sm font-bold border ${
              newest ? 'animate-pop bg-emerald-500/20 border-emerald-400 text-emerald-300' : 'bg-[#111827] border-slate-700/80 text-slate-200'
            }">
              ${highlightDigit(item, st.digitIndex, false)}
            </div>
          `;
        }).join('');

    return `
      <div class="rounded-xl border p-2 flex flex-col justify-between min-h-[145px] transition-all ${boxCls}">
        <div class="flex-1 flex flex-col-reverse gap-1.5 justify-start mb-2">${itemsHtml}</div>
        <div class="pt-1.5 border-t border-slate-800 flex items-center justify-between">
          <span class="text-[10px] font-mono text-slate-500">Digit</span>
          <span class="px-2 py-0.5 rounded bg-slate-800 text-sky-400 font-mono text-xs font-bold">${bIdx}</span>
        </div>
      </div>
    `;
  }).join('');
}

// --- COUNTING SORT STATE & STEPPER ---
function initCountingState() {
  const capped = baseArray.map(v => Math.min(v, 20));
  const maxVal = Math.max(...capped);
  countingHistory = [];
  countingState = {
    input: capped,
    maxVal: maxVal,
    count: Array(maxVal + 1).fill(0),
    output: Array(capped.length).fill(null),
    phase: 'count',
    idx: 0,
    activeCountIdx: -1,
    activeOutputIdx: -1,
    stepCount: 0,
    explanation: 'Press <span class="text-emerald-400 font-bold">Next Step →</span> to count key frequencies.'
  };
}

function stepCounting() {
  if (countingState.phase === 'done') {
    stopAutoPlay();
    return;
  }

  countingHistory.push(cloneState(countingState));
  const st = countingState;
  st.stepCount++;

  if (st.phase === 'count') {
    const val = st.input[st.idx];
    st.count[val]++;
    st.activeCountIdx = val;
    st.explanation = `<span class="text-sky-400 font-mono font-bold">[1. Tally]</span> Read <span class="text-white font-mono font-bold">${val}</span> → incremented <span class="text-emerald-400 font-mono font-bold">count[${val}]</span> to ${st.count[val]}.`;
    st.idx++;
    if (st.idx >= st.input.length) {
      st.phase = 'prefix';
      st.idx = 1;
      st.activeCountIdx = -1;
    }
  } else if (st.phase === 'prefix') {
    if (st.idx <= st.maxVal) {
      const prev = st.count[st.idx - 1];
      const curr = st.count[st.idx];
      st.count[st.idx] = prev + curr;
      st.activeCountIdx = st.idx;
      st.explanation = `<span class="text-amber-300 font-mono font-bold">[2. Prefix Sum]</span> <span class="font-mono text-emerald-400">count[${st.idx}] = ${curr} + ${prev} = ${st.count[st.idx]}</span> (ending boundary).`;
      st.idx++;
    }
    if (st.idx > st.maxVal) {
      st.phase = 'place';
      st.idx = st.input.length - 1;
    }
  } else if (st.phase === 'place') {
    const val = st.input[st.idx];
    const pos = st.count[val] - 1;
    st.output[pos] = val;
    st.count[val]--;
    st.activeCountIdx = val;
    st.activeOutputIdx = pos;
    st.explanation = `<span class="text-emerald-400 font-mono font-bold">[3. Stable Place]</span> Placed <span class="text-white font-mono font-bold">${val}</span> at <span class="text-sky-400 font-mono font-bold">output[${pos}]</span>.`;
    st.idx--;
    if (st.idx < 0) {
      st.phase = 'done';
      st.activeCountIdx = -1;
      st.activeOutputIdx = -1;
      st.explanation = `<span class="text-emerald-400 font-bold">✓ Counting Sort Complete!</span> Sorted in linear <span class="font-mono">O(n + k)</span> time.`;
      stopAutoPlay();
    }
  }

  renderCounting();
  updateHistoryButtons();
}

function renderCounting() {
  const st = countingState;
  document.getElementById('step-explanation').innerHTML = st.explanation;
  document.getElementById('counting-range-badge').textContent = `k = ${st.maxVal} (0..${st.maxVal})`;
  document.getElementById('counting-step-counter').textContent = `Step ${st.stepCount}`;

  const phaseMap = {
    count: '1. Frequency Tally',
    prefix: '2. Cumulative Prefix Sums',
    place: '3. Backward Stable Placement',
    done: 'Sorted ✓'
  };
  document.getElementById('counting-phase-badge').textContent = phaseMap[st.phase];

  document.getElementById('counting-input-container').innerHTML = st.input.map((val, i) => {
    const curr = (st.phase === 'count' || st.phase === 'place') && i === st.idx;
    return `
      <div class="px-3.5 py-1.5 rounded-xl border font-mono text-sm font-bold flex flex-col items-center min-w-[50px] ${
        curr ? 'bg-sky-500/20 border-sky-400 text-white scale-105 neon-blue' : 'bg-[#090d16] border-slate-700 text-slate-200'
      }">
        <span>${val}</span>
        <span class="text-[10px] font-normal text-slate-500">[${i}]</span>
      </div>
    `;
  }).join('');

  document.getElementById('counting-count-container').innerHTML = st.count.map((cnt, key) => {
    const hit = key === st.activeCountIdx;
    return `
      <div class="px-2.5 py-1.5 rounded-xl border font-mono flex flex-col items-center min-w-[48px] ${
        hit ? 'bg-emerald-500/20 border-emerald-400 text-emerald-300 scale-105 neon-green' : 'bg-[#090d16] border-slate-800 text-slate-300'
      }">
        <span class="text-[10px] text-sky-400">k=${key}</span>
        <span class="text-sm font-bold">${cnt}</span>
      </div>
    `;
  }).join('');

  document.getElementById('counting-output-container').innerHTML = st.output.map((val, i) => {
    const filled = val !== null;
    const justPlaced = i === st.activeOutputIdx;
    return `
      <div class="px-3.5 py-1.5 rounded-xl border font-mono text-sm font-bold flex flex-col items-center min-w-[50px] ${
        st.phase === 'done'
          ? 'bg-emerald-500/15 border-emerald-500/50 text-emerald-300'
          : justPlaced
          ? 'animate-pop bg-emerald-500/25 border-emerald-400 text-white neon-green'
          : filled
          ? 'bg-[#090d16] border-sky-500/40 text-sky-300'
          : 'bg-[#090d16]/50 border-dashed border-slate-800 text-slate-600'
      }">
        <span>${filled ? val : '—'}</span>
        <span class="text-[10px] font-normal text-slate-500">[${i}]</span>
      </div>
    `;
  }).join('');
}

// --- UNIFIED NEXT / PREVIOUS / AUTOPLAY ---
function handleNextStep() {
  if (currentAlgorithm === 'radix') stepRadix();
  else stepCounting();
}

function handlePrevStep() {
  stopAutoPlay();
  if (currentAlgorithm === 'radix' && radixHistory.length > 0) {
    radixState = radixHistory.pop();
    renderRadix();
  } else if (currentAlgorithm === 'counting' && countingHistory.length > 0) {
    countingState = countingHistory.pop();
    renderCounting();
  }
  updateHistoryButtons();
}

function toggleAutoPlay() {
  if (autoPlayTimer) {
    stopAutoPlay();
  } else {
    const isDone = (currentAlgorithm === 'radix' && radixState.phase === 'done') ||
                   (currentAlgorithm === 'counting' && countingState.phase === 'done');
    if (isDone) resetVisualizer();

    document.getElementById('autoplay-icon').textContent = '⏸';
    document.getElementById('autoplay-label').textContent = 'Pause';
    handleNextStep();
    autoPlayTimer = setInterval(handleNextStep, 700);
  }
}

function stopAutoPlay() {
  if (autoPlayTimer) {
    clearInterval(autoPlayTimer);
    autoPlayTimer = null;
  }
  document.getElementById('autoplay-icon').textContent = '▶';
  document.getElementById('autoplay-label').textContent = 'Auto';
}

// =========================================================================
// 3. COMPLEXITY CROSSOVER SIMULATOR
// =========================================================================
function updateComplexitySim() {
  const n = Number(document.getElementById('sim-n').value);
  const d = Number(document.getElementById('sim-d').value);
  const k = Number(document.getElementById('sim-k').value);

  document.getElementById('sim-n-val').textContent = n.toLocaleString('en-US');
  document.getElementById('sim-d-val').textContent = `${d} digits`;
  document.getElementById('sim-k-val').textContent = k.toLocaleString('en-US');

  const compOps = Math.round(n * Math.log2(n));
  const radixOps = d * (n + 10);
  const countingOps = n + k;

  document.getElementById('ops-comparison').textContent = `${compOps.toLocaleString('en-US')} ops`;
  document.getElementById('ops-radix').textContent = `${radixOps.toLocaleString('en-US')} ops`;
  document.getElementById('ops-counting').textContent = `${countingOps.toLocaleString('en-US')} ops`;

  const maxOps = Math.max(compOps, radixOps, countingOps);
  document.getElementById('bar-comparison').style.width = `${Math.max(4, (compOps / maxOps) * 100)}%`;
  document.getElementById('bar-radix').style.width = `${Math.max(4, (radixOps / maxOps) * 100)}%`;
  document.getElementById('bar-counting').style.width = `${Math.max(4, (countingOps / maxOps) * 100)}%`;

  const verdict = document.getElementById('sim-verdict');
  const logN = Math.log2(n).toFixed(1);

  if (radixOps < compOps && countingOps < compOps) {
    verdict.className = 'p-3 rounded-xl bg-emerald-500/10 border border-emerald-500/30 text-xs text-emerald-200';
    verdict.innerHTML = `<strong>Both Beat O(n log n):</strong> Since <code>d = ${d} &lt; log₂(${n.toLocaleString()}) ≈ ${logN}</code> and <code>k = ${k.toLocaleString()}</code> is bounded, linear sorting outperforms comparison sorting.`;
  } else if (k > compOps) {
    verdict.className = 'p-3 rounded-xl bg-rose-500/10 border border-rose-500/30 text-xs text-rose-200';
    verdict.innerHTML = `<strong>Counting Sort Limit Hit (k ≫ n):</strong> Key range <code>k = ${k.toLocaleString()}</code> exceeds <code>n log n</code>, wasting time &amp; memory. <strong>Radix Sort</strong> avoids this by splitting keys into <code>d</code> digits.`;
  } else {
    verdict.className = 'p-3 rounded-xl bg-amber-500/10 border border-amber-500/30 text-xs text-amber-200';
    verdict.innerHTML = `<strong>Crossover Region:</strong> Digit count <code>d = ${d}</code> approaches <code>log₂(n) ≈ ${logN}</code>, narrowing the asymptotic advantage over Merge/Quick Sort.`;
  }
}

// =========================================================================
// 4. PYTHON CODE COPY & BLOB DOWNLOAD (.py FILE)
// =========================================================================
function copyPythonCode(btn) {
  const code = document.getElementById('python-source-code').innerText;
  const ta = document.createElement('textarea');
  ta.value = code;
  document.body.appendChild(ta);
  ta.select();
  document.execCommand('copy');
  document.body.removeChild(ta);

  const orig = btn.textContent;
  btn.textContent = 'Copied ✓';
  btn.classList.add('text-emerald-400');
  setTimeout(() => {
    btn.textContent = orig;
    btn.classList.remove('text-emerald-400');
  }, 1800);
}

function downloadPythonFile() {
  const code = document.getElementById('python-source-code').innerText;
  const blob = new Blob([code], { type: 'text/x-python;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = 'sorting.py';
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
  URL.revokeObjectURL(url);
}

// =========================================================================
// 5. SELF-CHECK QUIZ (4 QUESTIONS WITH INSTANT FEEDBACK)
// =========================================================================
const QUIZ_DATA = [
  {
    q: "1. Why MUST the inner digit-sorting subroutine in LSD Radix Sort be stable?",
    options: [
      "To reduce memory usage from O(n) to O(1)",
      "So that ties in the current digit preserve the sorted order from previous less-significant digits",
      "Because unstable sorting cannot handle base-10 numbers"
    ],
    correct: 1,
    explanation: "Correct! Stability guarantees that when two numbers share the same current digit (e.g., 170 and 75 both have 7 in the tens place), their earlier ordering (170 vs 75) is preserved."
  },
  {
    q: "2. What is the worst-case time complexity of Counting Sort when sorting n integers in the range [0, k]?",
    options: [
      "O(n log k)",
      "O(n + k)",
      "O(n · k)"
    ],
    correct: 1,
    explanation: "Correct! Counting Sort makes one O(n) pass to count keys, one O(k) pass for prefix sums, and one O(n) pass to build the output array: O(n + k)."
  },
  {
    q: "3. Which scenario represents a major limitation where Counting Sort performs poorly compared to Quick Sort?",
    options: [
      "Sorting 1,000,000 student exam scores between 0 and 100",
      "Sorting 10 integers whose values range from 0 to 1,000,000,000 (k ≫ n)",
      "Sorting an array containing duplicate numbers"
    ],
    correct: 1,
    explanation: "Correct! When k = 10⁹ and n = 10, Counting Sort must allocate and scan a 1-billion-element count array, whereas Quick Sort finishes in ~30 comparisons."
  },
  {
    q: "4. How do Counting Sort and Radix Sort bypass the Ω(n log n) lower bound for sorting?",
    options: [
      "By using a faster binary search tree",
      "By avoiding pairwise element comparisons and using key/digit values directly as array indices",
      "By sorting elements in parallel across multiple CPU cores"
    ],
    correct: 1,
    explanation: "Correct! The Ω(n log n) lower bound applies strictly to comparison-based decision trees. Direct address indexing extracts multiple bits of information per operation."
  }
];

let quizAnswers = Array(QUIZ_DATA.length).fill(null);

function renderQuiz() {
  const container = document.getElementById('quiz-container');
  container.innerHTML = QUIZ_DATA.map((item, qIdx) => {
    const chosen = quizAnswers[qIdx];
    const optionsHtml = item.options.map((opt, oIdx) => {
      let btnCls = 'bg-[#111827] border-slate-800 text-slate-300 hover:border-slate-600';
      if (chosen !== null) {
        if (oIdx === item.correct) {
          btnCls = 'bg-emerald-500/15 border-emerald-500 text-emerald-200 font-semibold';
        } else if (oIdx === chosen && chosen !== item.correct) {
          btnCls = 'bg-rose-500/15 border-rose-500 text-rose-200';
        } else {
          btnCls = 'bg-[#111827]/60 border-slate-800/60 text-slate-500';
        }
      }
      return `
        <button onclick="answerQuiz(${qIdx}, ${oIdx})" class="w-full text-left px-3.5 py-2.5 rounded-xl border text-xs sm:text-sm transition-all ${btnCls}">
          <span class="font-mono font-bold mr-2">${String.fromCharCode(65 + oIdx)}.</span>${opt}
        </button>
      `;
    }).join('');

    const feedbackHtml = chosen !== null
      ? `<div class="mt-3 p-3 rounded-xl text-xs leading-relaxed ${
          chosen === item.correct
            ? 'bg-emerald-500/10 border border-emerald-500/30 text-emerald-300'
            : 'bg-rose-500/10 border border-rose-500/30 text-rose-300'
        }">${chosen === item.correct ? item.explanation : 'Incorrect — ' + item.explanation}</div>`
      : '';

    return `
      <div class="bg-[#090d16] border border-slate-800 rounded-2xl p-5 flex flex-col justify-between">
        <div>
          <h3 class="text-sm sm:text-base font-bold text-white mb-3">${item.q}</h3>
          <div class="space-y-2">${optionsHtml}</div>
        </div>
        ${feedbackHtml}
      </div>
    `;
  }).join('');
}

function answerQuiz(qIdx, oIdx) {
  quizAnswers[qIdx] = oIdx;
  const score = quizAnswers.reduce((acc, ans, idx) => acc + (ans === QUIZ_DATA[idx].correct ? 1 : 0), 0);
  document.getElementById('quiz-score-badge').textContent = `Score: ${score} / ${QUIZ_DATA.length}`;
  renderQuiz();
}

// Keyboard navigation: Left/Right arrows move slides (unless typing in input)
document.addEventListener('keydown', (e) => {
  if (document.activeElement.tagName === 'INPUT') return;
  if (e.key === 'ArrowRight') nextSlide();
  else if (e.key === 'ArrowLeft') prevSlide();
});

// Initialize everything on load
window.addEventListener('DOMContentLoaded', () => {
  goToSlide(0);
  initRadixState();
  renderRadix();
  updateHistoryButtons();
  updateComplexitySim();
  renderQuiz();
});